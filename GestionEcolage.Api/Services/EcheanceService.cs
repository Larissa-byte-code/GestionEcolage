// GestionEcolage.Api/Services/EcheanceService.cs
using System.Globalization;
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Services;

public class EcheanceService(AppDbContext db) : IEcheanceService
{
    private static readonly CultureInfo CultureFr = new("fr-FR");

    public async Task<IReadOnlyList<EcheanceResponse>> GenererEcheancesPourInscriptionAsync(
        int inscriptionId,
        CancellationToken cancellationToken = default)
    {
        var inscription = await db.Inscriptions
            .Include(i => i.Classe)
            .Include(i => i.AnneeScolaire)
            .FirstOrDefaultAsync(i => i.Id == inscriptionId, cancellationToken)
            ?? throw new NotFoundException($"L'inscription avec l'identifiant {inscriptionId} est introuvable.");

        var cycle = inscription.Classe.Niveau.GetCycle();

        var tarif = await db.Tarifs
            .AsNoTracking()
            .FirstOrDefaultAsync(
                t => t.AnneeScolaireId == inscription.AnneeScolaireId && t.Cycle == cycle,
                cancellationToken)
            ?? throw new BusinessRuleException(
                $"Aucun tarif d'écolage n'est configuré pour le cycle '{cycle.GetLibelle()}' sur l'année '{inscription.AnneeScolaire.Libelle}'.");

        // Clés (Année, Mois) des échéances déjà existantes pour éviter tout doublon
        var echeancesExistantes = await db.Echeances
            .AsNoTracking()
            .Where(e => e.InscriptionId == inscriptionId)
            .Select(e => new { e.Annee, e.Mois })
            .ToListAsync(cancellationToken);

        var clesExistantes = echeancesExistantes
            .Select(x => (x.Annee, x.Mois))
            .ToHashSet();

        // Génère les 10 mensualités (Septembre à Juin), chacune payable au plus tard le 5 du mois
        var moisScolaires = ListerMoisAnneeScolaire(
            inscription.AnneeScolaire.DateDebut,
            inscription.AnneeScolaire.DateFin);

        foreach (var (annee, mois) in moisScolaires)
        {
            if (!clesExistantes.Contains((annee, mois)))
            {
                var nomMois = CultureFr.DateTimeFormat.GetMonthName(mois);
                var nomMoisCapitalise = char.ToUpper(nomMois[0], CultureFr) + nomMois[1..];

                db.Echeances.Add(new Echeance
                {
                    InscriptionId = inscription.Id,
                    Libelle = $"Écolage {nomMoisCapitalise} {annee}",
                    Mois = mois,
                    Annee = annee,
                    MontantDu = tarif.MontantMensuel,
                    MontantPaye = 0m,
                    DateEcheance = new DateOnly(annee, mois, 5),
                    Statut = StatutEcheance.Impayee
                });
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        return await GetEcheancesByInscriptionAsync(inscriptionId, cancellationToken);
    }

    public async Task<IReadOnlyList<EcheanceResponse>> GetEcheancesByInscriptionAsync(
        int inscriptionId,
        CancellationToken cancellationToken = default)
    {
        var inscriptionExiste = await db.Inscriptions
            .AsNoTracking()
            .AnyAsync(i => i.Id == inscriptionId, cancellationToken);

        if (!inscriptionExiste)
        {
            throw new NotFoundException($"L'inscription avec l'identifiant {inscriptionId} est introuvable.");
        }

        return await db.Echeances
            .AsNoTracking()
            .Where(e => e.InscriptionId == inscriptionId)
            .OrderBy(e => e.DateEcheance)
            .Select(e => new EcheanceResponse
            {
                Id = e.Id,
                InscriptionId = e.InscriptionId,
                Libelle = e.Libelle,
                Mois = e.Mois,
                Annee = e.Annee,
                MontantDu = e.MontantDu,
                MontantPaye = e.MontantPaye,
                ResteAPayer = e.MontantDu - e.MontantPaye,
                DateEcheance = e.DateEcheance,
                Statut = e.Statut
            })
            .ToListAsync(cancellationToken);
    }

    private static List<(int Annee, int Mois)> ListerMoisAnneeScolaire(DateOnly dateDebut, DateOnly dateFin)
    {
        var resultat = new List<(int Annee, int Mois)>();
        var curseur = new DateOnly(dateDebut.Year, dateDebut.Month, 1);
        var limite = new DateOnly(dateFin.Year, dateFin.Month, 1);

        while (curseur <= limite)
        {
            resultat.Add((curseur.Year, curseur.Month));
            curseur = curseur.AddMonths(1);
        }

        return resultat;
    }
}
