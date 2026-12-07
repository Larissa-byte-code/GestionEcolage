// GestionEcolage.Api/Services/AnneeScolaireService.cs
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Services;

public class AnneeScolaireService(AppDbContext db) : IAnneeScolaireService
{
    public async Task<AnneeScolaireResponse> CreateAsync(
        CreateAnneeScolaireRequest request,
        CancellationToken cancellationToken = default)
    {
        // Vérification métier : la fin de l'année scolaire doit être après le début
        if (request.DateFin <= request.DateDebut)
        {
            throw new BusinessRuleException("La date de fin doit être strictement postérieure à la date de début.");
        }

        var libelleNormalise = request.Libelle.Trim();

        // Vérification d'unicité avant insertion
        var existeDeja = await db.AnneesScolaires
            .AsNoTracking()
            .AnyAsync(a => a.Libelle == libelleNormalise, cancellationToken);

        if (existeDeja)
        {
            throw new ConflictException($"L'année scolaire '{libelleNormalise}' existe déjà.");
        }

        var anneeScolaire = new AnneeScolaire
        {
            Libelle = libelleNormalise,
            DateDebut = request.DateDebut,
            DateFin = request.DateFin,
            EstCourante = false
        };

        db.AnneesScolaires.Add(anneeScolaire);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (EstViolationIndexUnique(ex))
        {
            throw new ConflictException($"L'année scolaire '{libelleNormalise}' existe déjà.");
        }

        return new AnneeScolaireResponse
        {
            Id = anneeScolaire.Id,
            Libelle = anneeScolaire.Libelle,
            DateDebut = anneeScolaire.DateDebut,
            DateFin = anneeScolaire.DateFin,
            EstCourante = anneeScolaire.EstCourante
        };
    }

    public async Task<IReadOnlyList<AnneeScolaireResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.AnneesScolaires
            .AsNoTracking()
            .OrderByDescending(a => a.DateDebut)
            .Select(a => new AnneeScolaireResponse
            {
                Id = a.Id,
                Libelle = a.Libelle,
                DateDebut = a.DateDebut,
                DateFin = a.DateFin,
                EstCourante = a.EstCourante
            })
            .ToListAsync(cancellationToken);
    }

    public async Task DefinirCouranteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existe = await db.AnneesScolaires
            .AsNoTracking()
            .AnyAsync(a => a.Id == id, cancellationToken);

        if (!existe)
        {
            throw new NotFoundException($"L'année scolaire avec l'identifiant {id} est introuvable.");
        }

        // Transaction explicite : on repasse toutes les années à false avant d'activer la nouvelle
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        await db.AnneesScolaires
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.EstCourante, false), cancellationToken);

        await db.AnneesScolaires
            .Where(a => a.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.EstCourante, true), cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    private static bool EstViolationIndexUnique(DbUpdateException ex) =>
        ex.InnerException is SqlException { Number: 2601 or 2627 };
}
