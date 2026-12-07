// GestionEcolage.Api/Services/PaiementService.cs
using System.Data;
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Services;

public class PaiementService(AppDbContext db, IAuditService auditService) : IPaiementService
{
    public async Task<PaiementResponse> CreateAsync(
        CreatePaiementRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Mode == ModePaiement.MobileMoney && string.IsNullOrWhiteSpace(request.Reference))
        {
            throw new BusinessRuleException(
                "La référence de transaction Mobile Money (MVola, Orange Money ou Airtel Money) est obligatoire.");
        }

        // Transaction Serializable pour garantir une numérotation de reçu sans trou (AAAA-NNNNNN)
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

        var inscription = await db.Inscriptions
            .Include(i => i.Eleve)
                .ThenInclude(e => e.Parents)
                    .ThenInclude(ep => ep.Parent)
            .Include(i => i.Classe)
            .Include(i => i.AnneeScolaire)
            .FirstOrDefaultAsync(i => i.Id == request.InscriptionId, cancellationToken)
            ?? throw new NotFoundException($"L'inscription avec l'identifiant {request.InscriptionId} est introuvable.");

        // Vérification ou résolution automatique du parent payeur
        Parent? parentPayeur = null;
        if (request.ParentId.HasValue)
        {
            parentPayeur = await db.Parents
                .FirstOrDefaultAsync(p => p.Id == request.ParentId.Value, cancellationToken)
                ?? throw new NotFoundException($"Le parent avec l'identifiant {request.ParentId.Value} est introuvable.");
        }
        else
        {
            parentPayeur = inscription.Eleve.Parents
                .Where(ep => ep.EstContactPrincipal)
                .Select(ep => ep.Parent)
                .FirstOrDefault();
        }

        // Charger les mensualités impayées dans l'ordre chronologique
        var echeancesImpayees = await db.Echeances
            .Where(e => e.InscriptionId == inscription.Id && e.Statut == StatutEcheance.Impayee)
            .OrderBy(e => e.Annee)
            .ThenBy(e => e.Mois)
            .ToListAsync(cancellationToken);

        if (echeancesImpayees.Count == 0)
        {
            throw new BusinessRuleException("Toutes les mensualités de cette inscription sont déjà réglées.");
        }

        // Règle du cahier des charges : aucun trop-perçu autorisé
        if (request.NombreMois > echeancesImpayees.Count)
        {
            throw new BusinessRuleException(
                $"Impossible de régler {request.NombreMois} mois : il ne reste que {echeancesImpayees.Count} mois impayé(s) sur cette année scolaire.");
        }

        var echeancesASolder = echeancesImpayees.Take(request.NombreMois).ToList();
        var montantTotal = echeancesASolder.Sum(e => e.MontantDu);

        // Génération du numéro de reçu unique sans trou : AAAA-NNNNNN (ex: 2026-000001)
        var anneePrefixe = inscription.AnneeScolaire.DateDebut.Year;
        var prefixe = $"{anneePrefixe}-";

        var dernierNumero = await db.Paiements
            .Where(p => p.NumeroRecu.StartsWith(prefixe))
            .OrderByDescending(p => p.NumeroRecu)
            .Select(p => p.NumeroRecu)
            .FirstOrDefaultAsync(cancellationToken);

        int prochainCompteur = 1;
        if (dernierNumero is not null && int.TryParse(dernierNumero[prefixe.Length..], out var dernierCompteur))
        {
            prochainCompteur = dernierCompteur + 1;
        }

        var numeroRecu = $"{prefixe}{prochainCompteur:D6}";

        var paiement = new Paiement
        {
            NumeroRecu = numeroRecu,
            InscriptionId = inscription.Id,
            ParentId = parentPayeur?.Id,
            MontantTotal = montantTotal,
            DatePaiement = DateTime.UtcNow,
            Mode = request.Mode,
            Reference = string.IsNullOrWhiteSpace(request.Reference) ? null : request.Reference.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            EstAnnule = false
        };

        foreach (var echeance in echeancesASolder)
        {
            echeance.MontantPaye = echeance.MontantDu;
            echeance.Statut = StatutEcheance.Payee;

            paiement.Affectations.Add(new AffectationPaiement
            {
                Echeance = echeance,
                MontantAffecte = echeance.MontantDu
            });
        }

        db.Paiements.Add(paiement);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await auditService.EnregistrerAsync(
            "PAIEMENT_CREE",
            "Paiement",
            $"Reçu {paiement.NumeroRecu} encaissé ({paiement.MontantTotal:N0} Ar, {paiement.Mode}) pour {inscription.Eleve.Matricule}",
            cancellationToken);

        return MapToResponse(paiement, inscription, parentPayeur);
    }

    public async Task<PaiementResponse> AnnulerAsync(
        int paiementId,
        AnnulerPaiementRequest request,
        CancellationToken cancellationToken = default)
    {
        var paiement = await db.Paiements
            .Include(p => p.Inscription)
                .ThenInclude(i => i.Eleve)
            .Include(p => p.Inscription)
                .ThenInclude(i => i.Classe)
            .Include(p => p.Parent)
            .Include(p => p.Affectations)
                .ThenInclude(a => a.Echeance)
            .FirstOrDefaultAsync(p => p.Id == paiementId, cancellationToken)
            ?? throw new NotFoundException($"Le paiement avec l'identifiant {paiementId} est introuvable.");

        if (paiement.EstAnnule)
        {
            throw new BusinessRuleException($"Le reçu '{paiement.NumeroRecu}' est déjà annulé.");
        }

        // Libération des mensualités soldées par ce paiement
        foreach (var affectation in paiement.Affectations)
        {
            affectation.Echeance.MontantPaye = 0m;
            affectation.Echeance.Statut = StatutEcheance.Impayee;
        }

        paiement.EstAnnule = true;
        paiement.MotifAnnulation = request.MotifAnnulation.Trim();
        paiement.DateAnnulation = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        await auditService.EnregistrerAsync(
            "PAIEMENT_ANNULE",
            "Paiement",
            $"Annulation du reçu {paiement.NumeroRecu} ({paiement.MontantTotal:N0} Ar) — Motif : {paiement.MotifAnnulation}",
            cancellationToken);

        return MapToResponse(paiement, paiement.Inscription, paiement.Parent);
    }

    public async Task<PagedResponse<PaiementResponse>> GetPagedAsync(
        PaiementListQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.GetNormalizedPage();
        var pageSize = query.GetNormalizedPageSize();

        var requete = db.Paiements
            .AsNoTracking()
            .Include(p => p.Inscription)
                .ThenInclude(i => i.Eleve)
            .Include(p => p.Inscription)
                .ThenInclude(i => i.Classe)
            .Include(p => p.Parent)
            .Include(p => p.Affectations)
                .ThenInclude(a => a.Echeance)
            .AsQueryable();

        if (!query.InclureAnnules)
        {
            requete = requete.Where(p => !p.EstAnnule);
        }

        if (query.ClasseId.HasValue)
        {
            requete = requete.Where(p => p.Inscription.ClasseId == query.ClasseId.Value);
        }

        if (query.DateDebut.HasValue)
        {
            var debutUtc = query.DateDebut.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            requete = requete.Where(p => p.DatePaiement >= debutUtc);
        }

        if (query.DateFin.HasValue)
        {
            var finExclusiveUtc = query.DateFin.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            requete = requete.Where(p => p.DatePaiement < finExclusiveUtc);
        }

        var totalCount = await requete.CountAsync(cancellationToken);
        var items = await requete
            .OrderByDescending(p => p.DatePaiement)
            .ThenByDescending(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<PaiementResponse>
        {
            Items = items.Select(p => MapToResponse(p, p.Inscription, p.Parent)).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<SituationFinanciereResponse> GetSituationEleveAsync(
        int eleveId,
        int? anneeScolaireId = null,
        CancellationToken cancellationToken = default)
    {
        var eleveExiste = await db.Eleves.AsNoTracking().AnyAsync(e => e.Id == eleveId, cancellationToken);
        if (!eleveExiste)
        {
            throw new NotFoundException($"L'élève avec l'identifiant {eleveId} est introuvable.");
        }

        var anneeCible = await ResoudreAnneeScolaireAsync(anneeScolaireId, cancellationToken);

        var echeances = await db.Echeances
            .AsNoTracking()
            .Where(e => e.Inscription.EleveId == eleveId && e.Inscription.AnneeScolaireId == anneeCible.Id)
            .ToListAsync(cancellationToken);

        return CalculerSituation(anneeCible.Libelle, echeances);
    }

    public async Task<SituationFinanciereResponse> GetSituationParentAsync(
        int parentId,
        int? anneeScolaireId = null,

        CancellationToken cancellationToken = default)
    {
        var parentExiste = await db.Parents.AsNoTracking().AnyAsync(p => p.Id == parentId, cancellationToken);
        if (!parentExiste)
        {
            throw new NotFoundException($"Le parent avec l'identifiant {parentId} est introuvable.");
        }

        var anneeCible = await ResoudreAnneeScolaireAsync(anneeScolaireId, cancellationToken);

        var elevesIds = await db.EleveParents
            .AsNoTracking()
            .Where(ep => ep.ParentId == parentId)
            .Select(ep => ep.EleveId)
            .ToListAsync(cancellationToken);

        var echeances = await db.Echeances
            .AsNoTracking()
            .Where(e => elevesIds.Contains(e.Inscription.EleveId) && e.Inscription.AnneeScolaireId == anneeCible.Id)
            .ToListAsync(cancellationToken);

        return CalculerSituation(anneeCible.Libelle, echeances);
    }

    private async Task<AnneeScolaire> ResoudreAnneeScolaireAsync(int? anneeScolaireId, CancellationToken cancellationToken)
    {
        var annee = anneeScolaireId.HasValue
            ? await db.AnneesScolaires.AsNoTracking().FirstOrDefaultAsync(a => a.Id == anneeScolaireId.Value, cancellationToken)
            : await db.AnneesScolaires.AsNoTracking().FirstOrDefaultAsync(a => a.EstCourante, cancellationToken);

        return annee ?? throw new BusinessRuleException("Aucune année scolaire active trouvée.");
    }

    private static SituationFinanciereResponse CalculerSituation(string libelleAnnee, List<Echeance> echeances)
    {
        var aujourdhui = DateOnly.FromDateTime(DateTime.Today);
        var actives = echeances.Where(e => e.Statut != StatutEcheance.Annulee).ToList();
        var impayees = actives.Where(e => e.Statut == StatutEcheance.Impayee).ToList();

        return new SituationFinanciereResponse
        {
            AnneeScolaireLibelle = libelleAnnee,
            TotalDu = actives.Sum(e => e.MontantDu),
            TotalPaye = actives.Sum(e => e.MontantPaye),
            ResteAPayer = actives.Sum(e => e.MontantDu - e.MontantPaye),
            NombreEcheancesImpayees = impayees.Count,
            NombreEcheancesEnRetard = impayees.Count(e => e.DateEcheance < aujourdhui)
        };
    }

    private static PaiementResponse MapToResponse(Paiement p, Inscription inscription, Parent? parent) => new()
    {
        Id = p.Id,
        NumeroRecu = p.NumeroRecu,
        InscriptionId = p.InscriptionId,
        EleveMatricule = inscription.Eleve.Matricule,
        EleveNomComplet = $"{inscription.Eleve.Nom} {inscription.Eleve.Prenom}",
        ClasseNom = inscription.Classe.Nom,
        ParentId = parent?.Id,
        ParentNomComplet = parent is null ? null : $"{parent.Nom} {parent.Prenom}",
        MontantTotal = p.MontantTotal,
        DatePaiement = p.DatePaiement,
        Mode = p.Mode,
        Reference = p.Reference,
        Notes = p.Notes,
        EstAnnule = p.EstAnnule,
        MotifAnnulation = p.MotifAnnulation,
        DateAnnulation = p.DateAnnulation,
        Affectations = p.Affectations
            .OrderBy(a => a.Echeance.DateEcheance)
            .Select(a => new AffectationPaiementResponse
            {
                EcheanceId = a.EcheanceId,
                LibelleEcheance = a.Echeance.Libelle,
                DateEcheance = a.Echeance.DateEcheance,
                MontantAffecte = a.MontantAffecte
            })
            .ToList()
    };
}
