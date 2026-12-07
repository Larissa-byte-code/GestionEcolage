// GestionEcolage.Api/Services/TarifService.cs
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Services;

public class TarifService(AppDbContext db, IAuditService auditService) : ITarifService
{
    public async Task<TarifResponse> UpsertTarifAsync(
        UpsertTarifRequest request,
        CancellationToken cancellationToken = default)
    {
        var anneeExiste = await db.AnneesScolaires
            .AsNoTracking()
            .AnyAsync(a => a.Id == request.AnneeScolaireId, cancellationToken);

        if (!anneeExiste)
        {
            throw new NotFoundException($"L'année scolaire avec l'identifiant {request.AnneeScolaireId} est introuvable.");
        }

        var tarif = await db.Tarifs.FirstOrDefaultAsync(
            t => t.AnneeScolaireId == request.AnneeScolaireId && t.Cycle == request.Cycle,
            cancellationToken);

        if (tarif is null)
        {
            tarif = new Tarif
            {
                AnneeScolaireId = request.AnneeScolaireId,
                Cycle = request.Cycle,
                MontantMensuel = request.MontantMensuel
            };
            db.Tarifs.Add(tarif);
        }
        else
        {
            tarif.MontantMensuel = request.MontantMensuel;
        }

        await db.SaveChangesAsync(cancellationToken);

        await auditService.EnregistrerAsync(
            "TARIF_MODIFIE",
            "Tarif",
            $"Tarif {tarif.Cycle} fixé à {tarif.MontantMensuel:N0} Ar/mois (Année ID {tarif.AnneeScolaireId})",
            cancellationToken);

        return new TarifResponse
        {
            Id = tarif.Id,
            AnneeScolaireId = tarif.AnneeScolaireId,
            Cycle = tarif.Cycle,
            CycleLibelle = tarif.Cycle.GetLibelle(),
            MontantMensuel = tarif.MontantMensuel
        };
    }

    public async Task<IReadOnlyList<TarifResponse>> GetTarifsByAnneeAsync(
        int? anneeScolaireId,
        CancellationToken cancellationToken = default)
    {
        int? anneeCibleId = anneeScolaireId;

        if (anneeCibleId is null)
        {
            anneeCibleId = await db.AnneesScolaires
                .AsNoTracking()
                .Where(a => a.EstCourante)
                .Select(a => (int?)a.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (anneeCibleId is null)
            {
                return [];
            }
        }

        var tarifs = await db.Tarifs
            .AsNoTracking()
            .Where(t => t.AnneeScolaireId == anneeCibleId.Value)
            .OrderBy(t => t.Cycle)
            .ToListAsync(cancellationToken);

        return tarifs.Select(t => new TarifResponse
        {
            Id = t.Id,
            AnneeScolaireId = t.AnneeScolaireId,
            Cycle = t.Cycle,
            CycleLibelle = t.Cycle.GetLibelle(),
            MontantMensuel = t.MontantMensuel
        }).ToList();
    }
}