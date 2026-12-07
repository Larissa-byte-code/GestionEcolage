// GestionEcolage.Api/Services/EleveService.cs
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Services;

public class EleveService(AppDbContext db) : IEleveService
{
    public async Task<EleveResponse> CreateAsync(CreateEleveRequest request, CancellationToken cancellationToken = default)
    {
        var matriculeNormalise = request.Matricule.Trim().ToUpperInvariant();

        var existeDeja = await db.Eleves
            .AsNoTracking()
            .AnyAsync(e => e.Matricule == matriculeNormalise, cancellationToken);

        if (existeDeja)
        {
            throw new ConflictException($"Un élève avec le matricule '{matriculeNormalise}' existe déjà.");
        }

        var eleve = new Eleve
        {
            Matricule = matriculeNormalise,
            Nom = request.Nom.Trim(),
            Prenom = request.Prenom.Trim(),
            DateNaissance = request.DateNaissance,
            Sexe = request.Sexe,
            EstActif = true
        };

        db.Eleves.Add(eleve);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EstViolationIndexUnique(ex))
        {
            throw new ConflictException($"Un élève avec le matricule '{matriculeNormalise}' existe déjà.");
        }

        return MapToResponse(eleve);
    }

    public async Task<PagedResponse<EleveResponse>> GetPagedAsync(EleveListQuery query, CancellationToken cancellationToken = default)
    {
        var page = query.GetNormalizedPage();
        var pageSize = query.GetNormalizedPageSize();

        var requete = db.Eleves.AsNoTracking();

        // Par défaut, si EstActif n'est pas précisé, on filtre sur les élèves actifs
        if (query.EstActif.HasValue)
        {
            requete = requete.Where(e => e.EstActif == query.EstActif.Value);
        }
        else
        {
            requete = requete.Where(e => e.EstActif);
        }

        // Recherche globale sur matricule, nom ou prénom
        if (!string.IsNullOrWhiteSpace(query.Recherche))
        {
            var motif = $"%{query.Recherche.Trim()}%";
            requete = requete.Where(e =>
                EF.Functions.Like(e.Matricule, motif) ||
                EF.Functions.Like(e.Nom, motif) ||
                EF.Functions.Like(e.Prenom, motif));
        }

        var requeteProjetee = requete
            .OrderBy(e => e.Nom)
            .ThenBy(e => e.Prenom)
            .Select(e => new EleveResponse
            {
                Id = e.Id,
                Matricule = e.Matricule,
                Nom = e.Nom,
                Prenom = e.Prenom,
                DateNaissance = e.DateNaissance,
                Sexe = e.Sexe,
                EstActif = e.EstActif
            });

        return await requeteProjetee.ToPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<EleveResponse> UpdateAsync(int id, UpdateEleveRequest request, CancellationToken cancellationToken = default)
    {
        var eleve = await db.Eleves.FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException($"L'élève avec l'identifiant {id} est introuvable.");

        var matriculeNormalise = request.Matricule.Trim().ToUpperInvariant();

        var doublonMatricule = await db.Eleves
            .AsNoTracking()
            .AnyAsync(e => e.Matricule == matriculeNormalise && e.Id != id, cancellationToken);

        if (doublonMatricule)
        {
            throw new ConflictException($"Un autre élève possède déjà le matricule '{matriculeNormalise}'.");
        }

        eleve.Matricule = matriculeNormalise;
        eleve.Nom = request.Nom.Trim();
        eleve.Prenom = request.Prenom.Trim();
        eleve.DateNaissance = request.DateNaissance;
        eleve.Sexe = request.Sexe;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EstViolationIndexUnique(ex))
        {
            throw new ConflictException($"Un autre élève possède déjà le matricule '{matriculeNormalise}'.");
        }

        return MapToResponse(eleve);
    }

    public async Task ArchiverAsync(int id, CancellationToken cancellationToken = default)
    {
        var eleve = await db.Eleves.FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException($"L'élève avec l'identifiant {id} est introuvable.");

        eleve.EstActif = false;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<EleveParentResponse> RattacherParentAsync(
        int eleveId,
        RattacherParentRequest request,
        CancellationToken cancellationToken = default)
    {
        var eleveExiste = await db.Eleves.AsNoTracking().AnyAsync(e => e.Id == eleveId, cancellationToken);
        if (!eleveExiste)
        {
            throw new NotFoundException($"L'élève avec l'identifiant {eleveId} est introuvable.");
        }

        var parent = await db.Parents.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.ParentId, cancellationToken)
            ?? throw new NotFoundException($"Le parent avec l'identifiant {request.ParentId} est introuvable.");

        var dejaRattache = await db.EleveParents
            .AsNoTracking()
            .AnyAsync(ep => ep.EleveId == eleveId && ep.ParentId == request.ParentId, cancellationToken);

        if (dejaRattache)
        {
            throw new ConflictException("Ce parent est déjà rattaché à cet élève.");
        }

        // Si ce parent devient le contact principal, on retire le statut principal aux éventuels autres parents
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        if (request.EstContactPrincipal)
        {
            await db.EleveParents
                .Where(ep => ep.EleveId == eleveId && ep.EstContactPrincipal)
                .ExecuteUpdateAsync(s => s.SetProperty(ep => ep.EstContactPrincipal, false), cancellationToken);
        }

        var lien = new EleveParent
        {
            EleveId = eleveId,
            ParentId = request.ParentId,
            Lien = request.Lien,
            EstContactPrincipal = request.EstContactPrincipal
        };

        db.EleveParents.Add(lien);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new EleveParentResponse
        {
            EleveId = eleveId,
            ParentId = parent.Id,
            ParentNomComplet = $"{parent.Nom} {parent.Prenom}",
            ParentTelephone = parent.Telephone,
            ParentAdresse = parent.Adresse,
            Lien = lien.Lien,
            EstContactPrincipal = lien.EstContactPrincipal
        };
    }

    private static EleveResponse MapToResponse(Eleve e) => new()
    {
        Id = e.Id,
        Matricule = e.Matricule,
        Nom = e.Nom,
        Prenom = e.Prenom,
        DateNaissance = e.DateNaissance,
        Sexe = e.Sexe,
        EstActif = e.EstActif
    };

    private static bool EstViolationIndexUnique(DbUpdateException ex) =>
        ex.InnerException is SqlException { Number: 2601 or 2627 };
}
