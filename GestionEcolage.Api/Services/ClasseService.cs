// GestionEcolage.Api/Services/ClasseService.cs
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using GestionEcolage.Api.Exceptions;
namespace GestionEcolage.Api.Services;

public class ClasseService(AppDbContext db) : IClasseService
{
    public async Task<ClasseResponse> CreateAsync(
        CreateClasseRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Vérifier que l'année scolaire existe
        var anneeExiste = await db.AnneesScolaires
            .AsNoTracking()
            .AnyAsync(a => a.Id == request.AnneeScolaireId, cancellationToken);

        if (!anneeExiste)
        {
            throw new NotFoundException($"L'année scolaire avec l'identifiant {request.AnneeScolaireId} est introuvable.");
        }

        // 2. Vérifier qu'une classe identique (même année, même niveau, même section) n'existe pas déjà
        var classeExiste = await db.Classes
            .AsNoTracking()
            .AnyAsync(c =>
                c.AnneeScolaireId == request.AnneeScolaireId &&
                c.Niveau == request.Niveau &&
                c.Section == request.Section,
                cancellationToken);

        if (classeExiste)
        {
            throw new ConflictException(
                $"La classe '{request.Niveau.GetLibelle()}{request.Section}' existe déjà pour cette année scolaire.");
        }

        var classe = new Classe
        {
            AnneeScolaireId = request.AnneeScolaireId,
            Niveau = request.Niveau,
            Section = request.Section
        };

        db.Classes.Add(classe);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EstViolationIndexUnique(ex))
        {
            throw new ConflictException(
                $"La classe '{classe.Nom}' existe déjà pour cette année scolaire.");
        }

        return new ClasseResponse
        {
            Id = classe.Id,
            AnneeScolaireId = classe.AnneeScolaireId,
            Niveau = classe.Niveau,
            NiveauLibelle = classe.Niveau.GetLibelle(),
            Section = classe.Section,
            Nom = classe.Nom
        };
    }

    public async Task<PagedResponse<ClasseResponse>> GetPagedAsync(
        ClasseListQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.GetNormalizedPage();
        var pageSize = query.GetNormalizedPageSize();

        int? anneeCibleId = query.AnneeScolaireId;

        // Si anneeScolaireId n'est pas fourni, on prend automatiquement l'année courante
        if (anneeCibleId is null)
        {
            anneeCibleId = await db.AnneesScolaires
                .AsNoTracking()
                .Where(a => a.EstCourante)
                .Select(a => (int?)a.Id)
                .FirstOrDefaultAsync(cancellationToken);

            // Si aucune année n'est marquée courante, on renvoie une liste paginée vide
            if (anneeCibleId is null)
            {
                return new PagedResponse<ClasseResponse>
                {
                    Items = [],
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = 0,
                    TotalPages = 0
                };
            }
        }

        var requete = db.Classes
            .AsNoTracking()
            .Where(c => c.AnneeScolaireId == anneeCibleId.Value);

        if (query.Niveau is not null)
        {
            requete = requete.Where(c => c.Niveau == query.Niveau.Value);
        }

        // Tri par niveau scolaire (ordre numérique) puis par section (A, B...), puis projection vers ClasseResponse
        var requeteProjetee = requete
            .OrderBy(c => c.Niveau)
            .ThenBy(c => c.Section)
            .Select(c => new ClasseResponse
            {
                Id = c.Id,
                AnneeScolaireId = c.AnneeScolaireId,
                Niveau = c.Niveau,
                NiveauLibelle = c.Niveau.GetLibelle(),
                Section = c.Section,
                Nom = c.Niveau.GetLibelle() + c.Section.ToString()
            });

        return await requeteProjetee.ToPagedAsync(page, pageSize, cancellationToken);
    }

    private static bool EstViolationIndexUnique(DbUpdateException ex) =>
        ex.InnerException is SqlException { Number: 2601 or 2627 };
    
        // Retourne les élèves inscrits dans une classe avec leur parent principal, adresse et téléphone
    public async Task<IReadOnlyList<EleveClasseResponse>> GetElevesByClasseAsync(
        int classeId,
        CancellationToken cancellationToken = default)
    {
        var classeExiste = await db.Classes
            .AsNoTracking()
            .AnyAsync(c => c.Id == classeId, cancellationToken);

        if (!classeExiste)
        {
            throw new NotFoundException($"La classe avec l'identifiant {classeId} est introuvable.");
        }

        return await db.Inscriptions
            .AsNoTracking()
            .Where(i => i.ClasseId == classeId)
            .OrderBy(i => i.Eleve.Nom)
            .ThenBy(i => i.Eleve.Prenom)
            .Select(i => new EleveClasseResponse
            {
                InscriptionId = i.Id,
                EleveId = i.EleveId,
                Matricule = i.Eleve.Matricule,
                Nom = i.Eleve.Nom,
                Prenom = i.Eleve.Prenom,
                DateNaissance = i.Eleve.DateNaissance,
                Sexe = i.Eleve.Sexe,
                ParentPrincipalNomComplet = i.Eleve.Parents
                    .Where(ep => ep.EstContactPrincipal)
                    .Select(ep => ep.Parent.Nom + " " + ep.Parent.Prenom)
                    .FirstOrDefault(),
                ParentPrincipalAdresse = i.Eleve.Parents
                    .Where(ep => ep.EstContactPrincipal)
                    .Select(ep => ep.Parent.Adresse)
                    .FirstOrDefault(),
                ParentPrincipalTelephone = i.Eleve.Parents
                    .Where(ep => ep.EstContactPrincipal)
                    .Select(ep => ep.Parent.Telephone)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);
    }

}
