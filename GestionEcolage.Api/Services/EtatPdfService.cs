// GestionEcolage.Api/Services/EtatPdfService.cs
using System.Globalization;
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GestionEcolage.Api.Services;

public class EtatPdfService(AppDbContext db) : IEtatPdfService
{
    private static readonly CultureInfo CultureFr = new("fr-FR");

    private static string FormaterAriary(decimal montant) =>
        $"{Math.Round(montant, 0).ToString("N0", CultureFr)} Ar";

    public async Task<(byte[] ContenuPdf, string NomFichier)> GenererRecuPdfAsync(
        int paiementId,
        CancellationToken cancellationToken = default)
    {
        var paiement = await db.Paiements
            .AsNoTracking()
            .Include(p => p.Inscription).ThenInclude(i => i.Eleve)
            .Include(p => p.Inscription).ThenInclude(i => i.Classe)
            .Include(p => p.Inscription).ThenInclude(i => i.AnneeScolaire)
            .Include(p => p.Parent)
            .Include(p => p.Affectations).ThenInclude(a => a.Echeance)
            .FirstOrDefaultAsync(p => p.Id == paiementId, cancellationToken)
            ?? throw new NotFoundException($"Le paiement avec l'identifiant {paiementId} est introuvable.");

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Lato));

                page.Content().Column(col =>
                {
                    col.Item().Element(c => ComposerExemplaireRecu(c, paiement, "EXEMPLAIRE PARENT"));

                    col.Item().PaddingVertical(14).Row(row =>
                    {
                        row.RelativeItem().LineHorizontal(1).LineColor(Colors.Grey.Medium);
                        row.AutoItem().PaddingHorizontal(8).Text("--- Découper ici ---").FontSize(8).FontColor(Colors.Grey.Darken1);
                        row.RelativeItem().LineHorizontal(1).LineColor(Colors.Grey.Medium);
                    });

                    col.Item().Element(c => ComposerExemplaireRecu(c, paiement, "EXEMPLAIRE ÉCOLE (SOUCHE)"));
                });
            });
        }).GeneratePdf();

        return (pdfBytes, $"Recu_{paiement.NumeroRecu}.pdf");
    }

    private static void ComposerExemplaireRecu(IContainer container, Paiement paiement, string mentionExemplaire)
    {
        var modeLibelle = paiement.Mode == ModePaiement.MobileMoney
            ? $"Mobile Money ({paiement.Reference ?? "N/A"})"
            : "Espèces";

        container
            .Border(1)
            .BorderColor(Colors.Grey.Darken1)
            .Padding(14)
            .Column(col =>
            {
                col.Spacing(6);

                col.Item().Row(row =>
                {
                    row.RelativeItem().Column(left =>
                    {
                        left.Item().Text("ÉCOLE PRIVÉE — GESTION DE L'ÉCOLAGE").Bold().FontSize(12);
                        left.Item().Text($"Année scolaire : {paiement.Inscription.AnneeScolaire.Libelle}").FontSize(9);
                    });

                    row.ConstantItem(210).AlignRight().Column(right =>
                    {
                        right.Item().Text($"REÇU N° {paiement.NumeroRecu}").Bold().FontSize(13).FontColor(Colors.Blue.Darken2);
                        right.Item().Text(mentionExemplaire).Bold().FontSize(8).FontColor(Colors.Grey.Darken2);
                        right.Item().Text($"Date : {paiement.DatePaiement:dd/MM/yyyy HH:mm}").FontSize(9);
                    });
                });

                if (paiement.EstAnnule)
                {
                    col.Item()
                        .Background(Colors.Red.Lighten4)
                        .Padding(6)
                        .Text($"REÇU ANNULÉ LE {paiement.DateAnnulation:dd/MM/yyyy} — Motif : {paiement.MotifAnnulation}")
                        .Bold()
                        .FontColor(Colors.Red.Darken2);
                }

                col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);

                col.Item().Row(row =>
                {
                    row.RelativeItem().Column(c =>
                    {
                        c.Item().Text($"Élève : {paiement.Inscription.Eleve.Nom} {paiement.Inscription.Eleve.Prenom} ({paiement.Inscription.Eleve.Matricule})").Bold();
                        c.Item().Text($"Classe : {paiement.Inscription.Classe.Nom}");
                    });
                    row.RelativeItem().Column(c =>
                    {
                        var nomParent = paiement.Parent is null
                            ? "Non renseigné"
                            : $"{paiement.Parent.Nom} {paiement.Parent.Prenom} ({paiement.Parent.Telephone})";
                        c.Item().Text($"Parent / Payeur : {nomParent}");
                        c.Item().Text($"Mode de règlement : {modeLibelle}");
                    });
                });

                col.Item().PaddingTop(4).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Mensualité réglée").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Date limite").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).AlignRight().Text("Montant").Bold();
                    });

                    foreach (var aff in paiement.Affectations.OrderBy(a => a.Echeance.DateEcheance))
                    {
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(aff.Echeance.Libelle);
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{aff.Echeance.DateEcheance:dd/MM/yyyy}");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(FormaterAriary(aff.MontantAffecte));
                    }
                });

                col.Item().PaddingTop(4).Row(row =>
                {
                    row.RelativeItem().Text("Signature & Cachet de la caisse :").FontSize(9).Italic();
                    row.ConstantItem(200).AlignRight().Text($"TOTAL PAYÉ : {FormaterAriary(paiement.MontantTotal)}").Bold().FontSize(12);
                });
            });
    }
    public async Task<(byte[] ContenuPdf, string NomFichier)> GenererListeClassePdfAsync(
        int classeId,
        CancellationToken cancellationToken = default)
    {
        var classe = await db.Classes
            .AsNoTracking()
            .Include(c => c.AnneeScolaire)
            .FirstOrDefaultAsync(c => c.Id == classeId, cancellationToken)
            ?? throw new NotFoundException($"La classe avec l'identifiant {classeId} est introuvable.");

        var eleves = await db.Inscriptions
            .AsNoTracking()
            .Where(i => i.ClasseId == classeId)
            .OrderBy(i => i.Eleve.Nom)
            .ThenBy(i => i.Eleve.Prenom)
            .Select(i => new
            {
                i.Eleve.Matricule,
                NomComplet = i.Eleve.Nom + " " + i.Eleve.Prenom,
                Parent = i.Eleve.Parents
                    .Where(ep => ep.EstContactPrincipal)
                    .Select(ep => new { Nom = ep.Parent.Nom + " " + ep.Parent.Prenom, ep.Parent.Telephone, ep.Parent.Adresse })
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Lato
                ));

                page.Header().Column(col =>
                {
                    col.Item().Text($"LISTE DES ÉLÈVES — CLASSE {classe.Nom} ({classe.AnneeScolaire.Libelle})").Bold().FontSize(14);
                    col.Item().Text($"Effectif : {eleves.Count} élève(s) — Édité le {DateTime.Now:dd/MM/yyyy}");
                    col.Item().PaddingVertical(6).LineHorizontal(1);
                });

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(28);
                        columns.ConstantColumn(85);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.ConstantColumn(85);
                        columns.RelativeColumn(2);
                        columns.ConstantColumn(90);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("N°").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Matricule").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Nom & Prénom").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Parent principal").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Téléphone").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Adresse").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Signature").Bold();
                    });

                    int index = 1;
                    foreach (var e in eleves)
                    {
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(index++.ToString());
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.Matricule);
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.NomComplet);
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.Parent?.Nom ?? "-");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.Parent?.Telephone ?? "-");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(e.Parent?.Adresse ?? "-");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text("");
                    }
                });
            });
        }).GeneratePdf();

        return (pdfBytes, $"Liste_Classe_{classe.Nom}_{classe.AnneeScolaire.Libelle}.pdf");
    }

    public async Task<EtatImpayesResponse> GetEtatImpayesAsync(
        int? classeId,
        int? mois,
        int? annee,
        CancellationToken cancellationToken = default)
    {
        var anneeCourante = await db.AnneesScolaires
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.EstCourante, cancellationToken)
            ?? throw new BusinessRuleException("Aucune année scolaire courante définie.");

        var aujourdhui = DateOnly.FromDateTime(DateTime.Today);

        var requete = db.Echeances
            .AsNoTracking()
            .Where(e => e.Inscription.AnneeScolaireId == anneeCourante.Id && e.Statut == StatutEcheance.Impayee);

        if (classeId.HasValue) requete = requete.Where(e => e.Inscription.ClasseId == classeId.Value);
        if (mois.HasValue) requete = requete.Where(e => e.Mois == mois.Value);
        if (annee.HasValue) requete = requete.Where(e => e.Annee == annee.Value);

        var donnees = await requete
            .OrderBy(e => e.Inscription.Classe.Niveau)
            .ThenBy(e => e.Inscription.Classe.Section)
            .ThenBy(e => e.Inscription.Eleve.Nom)
            .ThenBy(e => e.DateEcheance)
            .Select(e => new
            {
                e.Inscription.EleveId,
                e.Inscription.Eleve.Matricule,
                EleveNomComplet = e.Inscription.Eleve.Nom + " " + e.Inscription.Eleve.Prenom,
                ClasseNom = e.Inscription.Classe.Nom,
                ParentNom = e.Inscription.Eleve.Parents
                    .Where(ep => ep.EstContactPrincipal)
                    .Select(ep => ep.Parent.Nom + " " + ep.Parent.Prenom)
                    .FirstOrDefault(),
                ParentTel = e.Inscription.Eleve.Parents
                    .Where(ep => ep.EstContactPrincipal)
                    .Select(ep => ep.Parent.Telephone)
                    .FirstOrDefault(),
                e.Libelle,
                e.DateEcheance,
                e.MontantDu
            })
            .ToListAsync(cancellationToken);

        var lignes = donnees.Select(d => new ImpayeLigneResponse
        {
            EleveId = d.EleveId,
            Matricule = d.Matricule,
            EleveNomComplet = d.EleveNomComplet,
            ClasseNom = d.ClasseNom,
            ParentNomComplet = d.ParentNom,
            ParentTelephone = d.ParentTel,
            LibelleEcheance = d.Libelle,
            DateEcheance = d.DateEcheance,
            MontantDu = d.MontantDu,
            EstEnRetard = d.DateEcheance < aujourdhui
        }).ToList();

        return new EtatImpayesResponse
        {
            AnneeScolaireLibelle = anneeCourante.Libelle,
            NombreLignes = lignes.Count,
            TotalImpaye = lignes.Sum(l => l.MontantDu),
            Lignes = lignes
        };
    }
    public async Task<(byte[] ContenuPdf, string NomFichier)> GenererEtatImpayesPdfAsync(
        int? classeId,
        int? mois,
        int? annee,
        CancellationToken cancellationToken = default)
    {
        var etat = await GetEtatImpayesAsync(classeId, mois, annee, cancellationToken);

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Lato));

                page.Header().Column(col =>
                {
                    col.Item().Text($"ÉTAT DES IMPAYÉS D'ÉCOLAGE — {etat.AnneeScolaireLibelle}").Bold().FontSize(14);
                    col.Item().Text($"Nombre d'échéances impayées : {etat.NombreLignes} | Total impayé : {FormaterAriary(etat.TotalImpaye)}").Bold();
                    col.Item().PaddingVertical(6).LineHorizontal(1);
                });

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(60);
                        columns.ConstantColumn(80);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.ConstantColumn(80);
                        columns.RelativeColumn(2);
                        columns.ConstantColumn(85);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Classe").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Matricule").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Élève").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Parent").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Téléphone").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Mois concerné").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).AlignRight().Text("Montant dû").Bold();
                    });

                    foreach (var l in etat.Lignes)
                    {
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.ClasseNom);
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.Matricule);
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.EleveNomComplet);
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.ParentNomComplet ?? "-");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.ParentTelephone ?? "-");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.LibelleEcheance);
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(FormaterAriary(l.MontantDu));
                    }
                });
            });
        }).GeneratePdf();

        return (pdfBytes, $"Etat_Impayes_{etat.AnneeScolaireLibelle}.pdf");
    }

    public async Task<JournalEncaissementsResponse> GetJournalEncaissementsAsync(
        DateOnly? dateDebut,
        DateOnly? dateFin,
        int? classeId,
        CancellationToken cancellationToken = default)
    {
        var requete = db.Paiements.AsNoTracking().Where(p => !p.EstAnnule);

        if (classeId.HasValue) requete = requete.Where(p => p.Inscription.ClasseId == classeId.Value);
        if (dateDebut.HasValue)
        {
            var debutUtc = dateDebut.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            requete = requete.Where(p => p.DatePaiement >= debutUtc);
        }
        if (dateFin.HasValue)
        {
            var finExclusiveUtc = dateFin.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            requete = requete.Where(p => p.DatePaiement < finExclusiveUtc);
        }

        var lignes = await requete
            .OrderBy(p => p.NumeroRecu)
            .Select(p => new JournalEncaissementLigneResponse
            {
                PaiementId = p.Id,
                NumeroRecu = p.NumeroRecu,
                DatePaiement = p.DatePaiement,
                EleveMatricule = p.Inscription.Eleve.Matricule,
                EleveNomComplet = p.Inscription.Eleve.Nom + " " + p.Inscription.Eleve.Prenom,
                ClasseNom = p.Inscription.Classe.Nom,
                ParentNomComplet = p.Parent == null ? null : p.Parent.Nom + " " + p.Parent.Prenom,
                Mode = p.Mode,
                Reference = p.Reference,
                MontantTotal = p.MontantTotal
            })
            .ToListAsync(cancellationToken);

        var totalEspeces = lignes.Where(l => l.Mode == ModePaiement.Especes).Sum(l => l.MontantTotal);
        var totalMobileMoney = lignes.Where(l => l.Mode == ModePaiement.MobileMoney).Sum(l => l.MontantTotal);

        return new JournalEncaissementsResponse
        {
            DateDebut = dateDebut,
            DateFin = dateFin,
            NombreRecus = lignes.Count,
            TotalEspeces = totalEspeces,
            TotalMobileMoney = totalMobileMoney,
            TotalGeneral = totalEspeces + totalMobileMoney,
            Lignes = lignes
        };
    }

    public async Task<(byte[] ContenuPdf, string NomFichier)> GenererJournalEncaissementsPdfAsync(
        DateOnly? dateDebut,
        DateOnly? dateFin,
        int? classeId,
        CancellationToken cancellationToken = default)
    {
        var journal = await GetJournalEncaissementsAsync(dateDebut, dateFin, classeId, cancellationToken);

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Lato));

                page.Header().Column(col =>
                {
                    col.Item().Text("JOURNAL DES ENCAISSEMENTS D'ÉCOLAGE").Bold().FontSize(14);
                    col.Item().Text($"Reçus : {journal.NombreRecus} | Espèces : {FormaterAriary(journal.TotalEspeces)} | Mobile Money : {FormaterAriary(journal.TotalMobileMoney)} | TOTAL : {FormaterAriary(journal.TotalGeneral)}").Bold();
                    col.Item().PaddingVertical(6).LineHorizontal(1);
                });

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(80);
                        columns.ConstantColumn(85);
                        columns.ConstantColumn(55);
                        columns.RelativeColumn(2);
                        columns.ConstantColumn(85);
                        columns.RelativeColumn(1.5f);
                        columns.ConstantColumn(85);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("N° Reçu").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Date").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Classe").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Élève").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Mode").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Référence").Bold();
                        header.Cell().Background(Colors.Grey.Lighten3).Padding(4).AlignRight().Text("Montant").Bold();
                    });

                    foreach (var l in journal.Lignes)
                    {
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.NumeroRecu);
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{l.DatePaiement:dd/MM/yyyy HH:mm}");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.ClasseNom);
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{l.EleveNomComplet} ({l.EleveMatricule})");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.Mode == ModePaiement.MobileMoney ? "Mobile Money" : "Espèces");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(l.Reference ?? "-");
                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(FormaterAriary(l.MontantTotal));
                    }
                });
            });
        }).GeneratePdf();

        return (pdfBytes, $"Journal_Encaissements_{DateTime.Today:yyyyMMdd}.pdf");
    }
}
