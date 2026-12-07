// GestionEcolage.Api/Services/InscriptionService.cs
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Services;

public class InscriptionService(
    AppDbContext db,
    IEcheanceService echeanceService) : IInscriptionService
{
    public async Task<InscriptionResponse> CreateAsync(
        CreateInscriptionRequest request,
        CancellationToken cancellationToken = default)
    {
        var eleve = await db.Eleves.AsNoTracking().FirstOrDefaultAsync(e => e.Id == request.EleveId, cancellationToken)
            ?? throw new NotFoundException($"L'élève avec l'identifiant {request.EleveId} est introuvable.");

        if (!eleve.EstActif)
        {
            throw new BusinessRuleException("Impossible d'inscrire un élève archivé.");
        }

        var classe = await db.Classes
            .Include(c => c.AnneeScolaire)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ClasseId, cancellationToken)
            ?? throw new NotFoundException($"La classe avec l'identifiant {request.ClasseId} est introuvable.");

        var dejaInscritCetteAnnee = await db.Inscriptions
            .AsNoTracking()
            .AnyAsync(i => i.EleveId == request.EleveId && i.AnneeScolaireId == classe.AnneeScolaireId, cancellationToken);

        if (dejaInscritCetteAnnee)
        {
            throw new ConflictException(
                $"L'élève '{eleve.Matricule}' est déjà inscrit pour l'année scolaire '{classe.AnneeScolaire.Libelle}'.");
        }

        var inscription = new Inscription
        {
            EleveId = eleve.Id,
            ClasseId = classe.Id,
            AnneeScolaireId = classe.AnneeScolaireId,
            DateInscription = request.DateInscription
        };

        db.Inscriptions.Add(inscription);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EstViolationIndexUnique(ex))
        {
            throw new ConflictException(
                $"L'élève '{eleve.Matricule}' est déjà inscrit pour cette année scolaire.");
        }

        // Génération automatique des 10 mensualités si le tarif du cycle est déjà configuré
        var cycle = classe.Niveau.GetCycle();
        var tarifConfigure = await db.Tarifs
            .AsNoTracking()
            .AnyAsync(t => t.AnneeScolaireId == classe.AnneeScolaireId && t.Cycle == cycle, cancellationToken);

        if (tarifConfigure)
        {
            await echeanceService.GenererEcheancesPourInscriptionAsync(inscription.Id, cancellationToken);
        }

        return new InscriptionResponse
        {
            Id = inscription.Id,
            EleveId = eleve.Id,
            EleveMatricule = eleve.Matricule,
            EleveNomComplet = $"{eleve.Nom} {eleve.Prenom}",
            ClasseId = classe.Id,
            ClasseNom = classe.Nom,
            AnneeScolaireId = classe.AnneeScolaireId,
            AnneeScolaireLibelle = classe.AnneeScolaire.Libelle,
            DateInscription = inscription.DateInscription
        };
    }

    public async Task<InscriptionResponse> ChangerClasseAsync(
        int inscriptionId,
        ChangerClasseRequest request,
        CancellationToken cancellationToken = default)
    {
        var inscription = await db.Inscriptions
            .Include(i => i.Eleve)
            .Include(i => i.AnneeScolaire)
            .FirstOrDefaultAsync(i => i.Id == inscriptionId, cancellationToken)
            ?? throw new NotFoundException($"L'inscription avec l'identifiant {inscriptionId} est introuvable.");

        var nouvelleClasse = await db.Classes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.NouvelleClasseId, cancellationToken)
            ?? throw new NotFoundException($"La classe avec l'identifiant {request.NouvelleClasseId} est introuvable.");

        if (nouvelleClasse.AnneeScolaireId != inscription.AnneeScolaireId)
        {
            throw new BusinessRuleException(
                "Le changement de classe doit se faire vers une classe de la même année scolaire.");
        }

        if (inscription.ClasseId == nouvelleClasse.Id)
        {
            throw new BusinessRuleException("L'élève est déjà affecté à cette classe.");
        }

        var historique = new HistoriqueChangementClasse
        {
            InscriptionId = inscription.Id,
            AncienneClasseId = inscription.ClasseId,
            NouvelleClasseId = nouvelleClasse.Id,
            DateChangement = DateTime.UtcNow,
            Motif = string.IsNullOrWhiteSpace(request.Motif) ? null : request.Motif.Trim()
        };

        inscription.ClasseId = nouvelleClasse.Id;
        db.HistoriqueChangementsClasse.Add(historique);

        await db.SaveChangesAsync(cancellationToken);

        return new InscriptionResponse
        {
            Id = inscription.Id,
            EleveId = inscription.EleveId,
            EleveMatricule = inscription.Eleve.Matricule,
            EleveNomComplet = $"{inscription.Eleve.Nom} {inscription.Eleve.Prenom}",
            ClasseId = nouvelleClasse.Id,
            ClasseNom = nouvelleClasse.Nom,
            AnneeScolaireId = inscription.AnneeScolaireId,
            AnneeScolaireLibelle = inscription.AnneeScolaire.Libelle,
            DateInscription = inscription.DateInscription
        };
    }

    private static bool EstViolationIndexUnique(DbUpdateException ex) =>
        ex.InnerException is SqlException { Number: 2601 or 2627 };
}
