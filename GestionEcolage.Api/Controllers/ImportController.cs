// GestionEcolage.Api/Controllers/ImportController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Exceptions;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;
using GestionEcolage.Api.Entities;
using Microsoft.AspNetCore.Authorization;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/import")]
[Authorize(Roles = $"{nameof(RoleUtilisateur.Direction)},{nameof(RoleUtilisateur.Secretariat)}")]

public class ImportController(IImportService importService) : ControllerBase
{
    // Télécharge un fichier modèle Excel (.xlsx) prêt à remplir
    [HttpGet("eleves/modele")]
    public IActionResult TelechargerModele()
    {
        var contenu = importService.GenererModeleExcel();
        return File(
            contenu,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "Modele_Import_Eleves.xlsx");
    }

    // Importe les élèves, parents et inscriptions depuis un fichier .xlsx
    // simuler=true (par défaut) valide le fichier ligne par ligne sans rien écrire en base
    // simuler=false effectue l'import réel en une seule transaction s'il n'y a aucune erreur
    [HttpPost("eleves")]
    public async Task<ActionResult<ImportElevesResponse>> ImporterEleves(
        IFormFile? fichier,
        [FromQuery] int? anneeScolaireId = null,
        [FromQuery] bool simuler = true,
        CancellationToken cancellationToken = default)
    {
        if (fichier is null || fichier.Length == 0)
        {
            throw new BusinessRuleException("Veuillez sélectionner un fichier Excel (.xlsx) non vide.");
        }

        await using var stream = fichier.OpenReadStream();
        var rapport = await importService.ImporterElevesAsync(
            stream,
            fichier.FileName,
            anneeScolaireId,
            simuler,
            cancellationToken);

        return Ok(rapport);
    }
}
