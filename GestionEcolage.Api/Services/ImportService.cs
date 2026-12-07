// GestionEcolage.Api/Services/ImportService.cs
using System.Globalization;
using ClosedXML.Excel;
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Services;

public class ImportService(AppDbContext db) : IImportService
{
    private sealed record LigneImportValide(
        int NumeroLigne,
        string Matricule,
        string NomEleve,
        string PrenomEleve,
        DateOnly DateNaissance,
        Sexe Sexe,
        int ClasseId,
        string ClasseNom,
        DateOnly DateInscription,
        string NomParent,
        string PrenomParent,
        LienParente LienParente,
        string TelephoneParent,
        string AdresseParent
    );

    public async Task<ImportElevesResponse> ImporterElevesAsync(
        Stream fichierExcel,
        string nomFichier,
        int? anneeScolaireId,
        bool simuler,
        CancellationToken cancellationToken = default)
    {
        if (!nomFichier.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException("Le fichier doit être au format Excel (.xlsx).");
        }

        // 1. Déterminer l'année scolaire cible (paramètre ou année courante)
        AnneeScolaire? anneeCible = anneeScolaireId.HasValue
            ? await db.AnneesScolaires.AsNoTracking().FirstOrDefaultAsync(a => a.Id == anneeScolaireId.Value, cancellationToken)
            : await db.AnneesScolaires.AsNoTracking().FirstOrDefaultAsync(a => a.EstCourante, cancellationToken);

        if (anneeCible is null)
        {
            throw new BusinessRuleException(
                "Aucune année scolaire cible trouvée. Définissez une année courante ou précisez anneeScolaireId.");
        }

        // 2. Charger les classes de l'année cible et les matricules déjà existants en base
        var classesAnnee = await db.Classes
            .AsNoTracking()
            .Where(c => c.AnneeScolaireId == anneeCible.Id)
            .ToListAsync(cancellationToken);

        var dictionnaireClasses = classesAnnee.ToDictionary(
            c => (c.Niveau, c.Section),
            c => c);

        var matriculesExistantsEnBase = (await db.Eleves
            .AsNoTracking()
            .Select(e => e.Matricule)
            .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var matriculesVusDansFichier = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var erreurs = new List<ImportLigneErreurResponse>();
        var lignesValides = new List<LigneImportValide>();

        // 3. Lecture et validation ligne par ligne du classeur Excel
        using var workbook = new XLWorkbook(fichierExcel);
        var worksheet = workbook.Worksheets.FirstOrDefault()
            ?? throw new BusinessRuleException("Le classeur Excel ne contient aucune feuille.");

        var derniereLigne = worksheet.LastRowUsed()?.RowNumber() ?? 1;
        if (derniereLigne < 2)
        {
            throw new BusinessRuleException("Le fichier Excel ne contient aucune ligne de données (ligne 2 et suivantes).");
        }

        int totalLignesLues = 0;

        for (int row = 2; row <= derniereLigne; row++)
        {
            var ligneExcel = worksheet.Row(row);

            // Ignorer les lignes totalement vides
            if (ligneExcel.Cells(1, 13).All(c => string.IsNullOrWhiteSpace(c.GetString())))
            {
                continue;
            }

            totalLignesLues++;

            string matriculeRaw = ligneExcel.Cell(1).GetString().Trim().ToUpperInvariant();
            string nomEleve = ligneExcel.Cell(2).GetString().Trim();
            string prenomEleve = ligneExcel.Cell(3).GetString().Trim();
            string sexeRaw = ligneExcel.Cell(5).GetString().Trim();
            string niveauRaw = ligneExcel.Cell(6).GetString().Trim();
            string sectionRaw = ligneExcel.Cell(7).GetString().Trim().ToUpperInvariant();
            string nomParent = ligneExcel.Cell(9).GetString().Trim();
            string prenomParent = ligneExcel.Cell(10).GetString().Trim();
            string lienRaw = ligneExcel.Cell(11).GetString().Trim();
            string telephoneParent = ligneExcel.Cell(12).GetString().Trim();
            string adresseParent = ligneExcel.Cell(13).GetString().Trim();

            var erreursLigne = new List<string>();

            // Validation du matricule et détection des doublons (base + fichier)
            if (string.IsNullOrWhiteSpace(matriculeRaw))
            {
                erreursLigne.Add("Le matricule est obligatoire.");
            }
            else if (matriculesExistantsEnBase.Contains(matriculeRaw))
            {
                erreursLigne.Add($"Le matricule '{matriculeRaw}' existe déjà dans la base de données.");
            }
            else if (!matriculesVusDansFichier.Add(matriculeRaw))
            {
                erreursLigne.Add($"Le matricule '{matriculeRaw}' est en doublon dans le fichier Excel.");
            }

            if (string.IsNullOrWhiteSpace(nomEleve)) erreursLigne.Add("Le nom de l'élève est obligatoire.");
            if (string.IsNullOrWhiteSpace(prenomEleve)) erreursLigne.Add("Le prénom de l'élève est obligatoire.");

            // Date de naissance
            if (!TryLireDateOnly(ligneExcel.Cell(4), out var dateNaissance))
            {
                erreursLigne.Add("La date de naissance est invalide (format attendu : AAAA-MM-JJ).");
            }

            // Sexe
            if (!TryParserSexe(sexeRaw, out var sexe))
            {
                erreursLigne.Add($"Sexe invalide '{sexeRaw}' (valeurs attendues : Masculin, Feminin).");
            }

            // Niveau et Section -> vérification de l'existence de la classe
            bool niveauOk = TryParserNiveau(niveauRaw, out var niveau);
            if (!niveauOk)
            {
                erreursLigne.Add($"Niveau scolaire inconnu '{niveauRaw}'.");
            }

            bool sectionOk = Enum.TryParse<Section>(sectionRaw, ignoreCase: true, out var section);
            if (!sectionOk)
            {
                erreursLigne.Add($"Section invalide '{sectionRaw}' (valeurs attendues : A, B).");
            }

            Classe? classeCible = null;
            if (niveauOk && sectionOk && !dictionnaireClasses.TryGetValue((niveau, section), out classeCible))
            {
                erreursLigne.Add($"La classe '{niveau.GetLibelle()}{section}' n'existe pas pour l'année '{anneeCible.Libelle}'.");
            }

            // Date d'inscription (facultative -> date du jour par défaut)
            DateOnly dateInscription = DateOnly.FromDateTime(DateTime.Today);
            if (!string.IsNullOrWhiteSpace(ligneExcel.Cell(8).GetString()) &&
                !TryLireDateOnly(ligneExcel.Cell(8), out dateInscription))
            {
                erreursLigne.Add("La date d'inscription est invalide (format attendu : AAAA-MM-JJ).");
            }

            // Validation parent
            if (string.IsNullOrWhiteSpace(nomParent)) erreursLigne.Add("Le nom du parent est obligatoire.");
            if (string.IsNullOrWhiteSpace(prenomParent)) erreursLigne.Add("Le prénom du parent est obligatoire.");
            if (string.IsNullOrWhiteSpace(telephoneParent)) erreursLigne.Add("Le téléphone du parent est obligatoire.");
            if (string.IsNullOrWhiteSpace(adresseParent)) erreursLigne.Add("L'adresse du parent est obligatoire.");

            if (!TryParserLienParente(lienRaw, out var lienParente))
            {
                erreursLigne.Add($"Lien de parenté invalide '{lienRaw}' (valeurs attendues : Pere, Mere, Tuteur).");
            }

            if (erreursLigne.Count > 0)
            {
                erreurs.Add(new ImportLigneErreurResponse
                {
                    NumeroLigne = row,
                    Matricule = string.IsNullOrWhiteSpace(matriculeRaw) ? null : matriculeRaw,
                    Message = string.Join(" ", erreursLigne)
                });
            }
                        else
            {
                lignesValides.Add(new LigneImportValide(
                    NumeroLigne: row,
                    Matricule: matriculeRaw,
                    NomEleve: nomEleve,
                    PrenomEleve: prenomEleve,
                    DateNaissance: dateNaissance,
                    Sexe: sexe,
                    ClasseId: classeCible!.Id,
                    ClasseNom: classeCible.Nom,
                    DateInscription: dateInscription,
                    NomParent: nomParent,
                    PrenomParent: prenomParent,
                    LienParente: lienParente,
                    TelephoneParent: telephoneParent,
                    AdresseParent: adresseParent
                ));
            }
        }

        var apercu = lignesValides
            .Select(l => new ImportLigneApercuResponse
            {
                NumeroLigne = l.NumeroLigne,
                Matricule = l.Matricule,
                EleveNomComplet = $"{l.NomEleve} {l.PrenomEleve}",
                ClasseNom = l.ClasseNom,
                ParentNomComplet = $"{l.NomParent} {l.PrenomParent}",
                ParentTelephone = l.TelephoneParent
            })
            .ToList();

        // 4. En mode simulation ou s'il y a au moins une erreur, on n'écrit rien en base
        if (simuler || erreurs.Count > 0)
        {
            return new ImportElevesResponse
            {
                ModeSimulation = simuler,
                ImportEffectue = false,
                AnneeScolaireLibelle = anneeCible.Libelle,
                TotalLignesLues = totalLignesLues,
                LignesValidesCount = lignesValides.Count,
                LignesEnErreurCount = erreurs.Count,
                ApercuValides = apercu,
                Erreurs = erreurs
            };
        }

        // 5. Import réel en une seule transaction SQL Server
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var parentsExistants = await db.Parents.ToListAsync(cancellationToken);
        var cacheParents = parentsExistants.ToDictionary(
            p => CleParent(p.Nom, p.Prenom, p.Telephone),
            p => p);

        foreach (var ligne in lignesValides)
        {
            var cleParent = CleParent(ligne.NomParent, ligne.PrenomParent, ligne.TelephoneParent);

            if (!cacheParents.TryGetValue(cleParent, out var parent))
            {
                parent = new Parent
                {
                    Nom = ligne.NomParent,
                    Prenom = ligne.PrenomParent,
                    Telephone = ligne.TelephoneParent,
                    Adresse = ligne.AdresseParent
                };
                db.Parents.Add(parent);
                cacheParents[cleParent] = parent;
            }

            var eleve = new Eleve
            {
                Matricule = ligne.Matricule,
                Nom = ligne.NomEleve,
                Prenom = ligne.PrenomEleve,
                DateNaissance = ligne.DateNaissance,
                Sexe = ligne.Sexe,
                EstActif = true
            };
            db.Eleves.Add(eleve);

            db.EleveParents.Add(new EleveParent
            {
                Eleve = eleve,
                Parent = parent,
                Lien = ligne.LienParente,
                EstContactPrincipal = true
            });

            db.Inscriptions.Add(new Inscription
            {
                Eleve = eleve,
                ClasseId = ligne.ClasseId,
                AnneeScolaireId = anneeCible.Id,
                DateInscription = ligne.DateInscription
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new ImportElevesResponse
        {
            ModeSimulation = false,
            ImportEffectue = true,
            AnneeScolaireLibelle = anneeCible.Libelle,
            TotalLignesLues = totalLignesLues,
            LignesValidesCount = lignesValides.Count,
            LignesEnErreurCount = 0,
            ApercuValides = apercu,
            Erreurs = []
        };
    }

    public byte[] GenererModeleExcel()
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Eleves");

        string[] entetes =
        [
            "Matricule", "NomEleve", "PrenomEleve", "DateNaissance", "Sexe",
            "Niveau", "Section", "DateInscription",
            "NomParent", "PrenomParent", "LienParente", "TelephoneParent", "AdresseParent"
        ];

        for (int col = 0; col < entetes.Length; col++)
        {
            var cell = ws.Cell(1, col + 1);
            cell.Value = entetes[col];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        ws.Cell(2, 1).Value = "EL-2026-101";
        ws.Cell(2, 2).Value = "Randria";
        ws.Cell(2, 3).Value = "Miora";
        ws.Cell(2, 4).Value = "2020-04-12";
        ws.Cell(2, 5).Value = "Feminin";
        ws.Cell(2, 6).Value = "CP";
        ws.Cell(2, 7).Value = "A";
        ws.Cell(2, 8).Value = "2026-09-01";
        ws.Cell(2, 9).Value = "Randria";
        ws.Cell(2, 10).Value = "Hery";
        ws.Cell(2, 11).Value = "Pere";
        ws.Cell(2, 12).Value = "0340011223";
        ws.Cell(2, 13).Value = "Lot IVG 12 Ambohibao";

        ws.Cell(3, 1).Value = "EL-2026-102";
        ws.Cell(3, 2).Value = "Randria";
        ws.Cell(3, 3).Value = "Tiana";
        ws.Cell(3, 4).Value = "2015-11-03";
        ws.Cell(3, 5).Value = "Masculin";
        ws.Cell(3, 6).Value = "6e";
        ws.Cell(3, 7).Value = "A";
        ws.Cell(3, 8).Value = "2026-09-01";
        ws.Cell(3, 9).Value = "Randria";
        ws.Cell(3, 10).Value = "Hery";
        ws.Cell(3, 11).Value = "Pere";
        ws.Cell(3, 12).Value = "0340011223";
        ws.Cell(3, 13).Value = "Lot IVG 12 Ambohibao";

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static string CleParent(string nom, string prenom, string telephone) =>
        $"{nom.Trim().ToUpperInvariant()}|{prenom.Trim().ToUpperInvariant()}|{telephone.Trim()}";

    private static bool TryLireDateOnly(IXLCell cell, out DateOnly date)
    {
        if (cell.DataType == XLDataType.DateTime)
        {
            date = DateOnly.FromDateTime(cell.GetDateTime());
            return true;
        }

        var texte = cell.GetString().Trim();
        return DateOnly.TryParseExact(
            texte,
            ["yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy"],
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date);
    }

    private static bool TryParserSexe(string valeur, out Sexe sexe)
    {
        switch (valeur.Trim().ToUpperInvariant())
        {
            case "M":
            case "MASCULIN":
                sexe = Sexe.Masculin;
                return true;
            case "F":
            case "FEMININ":
            case "FÉMININ":
                sexe = Sexe.Feminin;
                return true;
            default:
                sexe = default;
                return false;
        }
    }

    private static bool TryParserLienParente(string valeur, out LienParente lien)
    {
        switch (valeur.Trim().ToUpperInvariant())
        {
            case "PERE":
            case "PÈRE":
                lien = LienParente.Pere;
                return true;
            case "MERE":
            case "MÈRE":
                lien = LienParente.Mere;
                return true;
            case "TUTEUR":
                lien = LienParente.Tuteur;
                return true;
            default:
                lien = default;
                return false;
        }
    }

    private static bool TryParserNiveau(string valeur, out Niveau niveau)
    {
        switch (valeur.Trim().ToUpperInvariant())
        {
            case "6E":
            case "SIXIEME":
            case "SIXIÈME":
                niveau = Niveau.Sixieme;
                return true;
            case "5E":
            case "CINQUIEME":
            case "CINQUIÈME":
                niveau = Niveau.Cinquieme;
                return true;
            case "4E":
            case "QUATRIEME":
            case "QUATRIÈME":
                niveau = Niveau.Quatrieme;
                return true;
            case "3E":
            case "TROISIEME":
            case "TROISIÈME":
                niveau = Niveau.Troisieme;
                return true;
            case "PREMIERE":
            case "PREMIÈRE":
                niveau = Niveau.Premiere;
                return true;
            default:
                return Enum.TryParse(valeur.Trim(), ignoreCase: true, out niveau);
        }
    }
}
