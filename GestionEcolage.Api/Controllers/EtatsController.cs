// GestionEcolage.Api/Controllers/EtatsController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;
using GestionEcolage.Api.Entities;
using Microsoft.AspNetCore.Authorization;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/etats")]
public class EtatsController(IEtatPdfService etatPdfService) : ControllerBase
{
    [HttpGet("impayes")]
    [Authorize]
    public async Task<ActionResult<EtatImpayesResponse>> GetImpayes(
        [FromQuery] int? classeId,
        [FromQuery] int? mois,
        [FromQuery] int? annee,
        CancellationToken cancellationToken)
    {
        var etat = await etatPdfService.GetEtatImpayesAsync(classeId, mois, annee, cancellationToken);
        return Ok(etat);
    }

    [HttpGet("impayes/pdf")]
    [Authorize]
    public async Task<IActionResult> GetImpayesPdf(
        [FromQuery] int? classeId,
        [FromQuery] int? mois,
        [FromQuery] int? annee,
        CancellationToken cancellationToken)
    {
        var (contenu, nomFichier) = await etatPdfService.GenererEtatImpayesPdfAsync(classeId, mois, annee, cancellationToken);
        return File(contenu, "application/pdf", nomFichier);
    }

    [HttpGet("encaissements")]
    [Authorize(Roles = $"{nameof(RoleUtilisateur.Direction)},{nameof(RoleUtilisateur.Caissier)}")]
    public async Task<ActionResult<JournalEncaissementsResponse>> GetEncaissements(
        [FromQuery] DateOnly? dateDebut,
        [FromQuery] DateOnly? dateFin,
        [FromQuery] int? classeId,
        CancellationToken cancellationToken)
    {
        var journal = await etatPdfService.GetJournalEncaissementsAsync(dateDebut, dateFin, classeId, cancellationToken);
        return Ok(journal);
    }

    [HttpGet("encaissements/pdf")]
    
[Authorize(Roles = $"{nameof(RoleUtilisateur.Direction)},{nameof(RoleUtilisateur.Caissier)}")]
    public async Task<IActionResult> GetEncaissementsPdf(
        [FromQuery] DateOnly? dateDebut,
        [FromQuery] DateOnly? dateFin,
        [FromQuery] int? classeId,
        CancellationToken cancellationToken)
    {
        var (contenu, nomFichier) = await etatPdfService.GenererJournalEncaissementsPdfAsync(dateDebut, dateFin, classeId, cancellationToken);
        return File(contenu, "application/pdf", nomFichier);
    }
}
