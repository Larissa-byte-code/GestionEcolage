// GestionEcolage.Api/Controllers/PaiementsController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;
using GestionEcolage.Api.Entities;
using Microsoft.AspNetCore.Authorization;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/paiements")]
[Authorize]
public class PaiementsController(
    IPaiementService paiementService,
    IEtatPdfService etatPdfService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = $"{nameof(RoleUtilisateur.Direction)},{nameof(RoleUtilisateur.Caissier)}")]
    public async Task<ActionResult<PaiementResponse>> Create(
        [FromBody] CreatePaiementRequest request,
        CancellationToken cancellationToken)
    {
        var created = await paiementService.CreateAsync(request, cancellationToken);
        return Created($"/api/paiements/{created.Id}", created);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<PaiementResponse>>> GetAll(
        [FromQuery] PaiementListQuery query,
        CancellationToken cancellationToken)
    {
        var result = await paiementService.GetPagedAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:int}/annuler")]
    
	[Authorize(Roles = nameof(RoleUtilisateur.Direction))]

    public async Task<ActionResult<PaiementResponse>> Annuler(
        int id,
        [FromBody] AnnulerPaiementRequest request,
        CancellationToken cancellationToken)
    {
        var annule = await paiementService.AnnulerAsync(id, request, cancellationToken);
        return Ok(annule);
    }

    // Télécharge le reçu officiel PDF en 2 exemplaires (Parent + Souche École)
    [HttpGet("{id:int}/recu")]
    [Authorize(Roles = $"{nameof(RoleUtilisateur.Direction)},{nameof(RoleUtilisateur.Caissier)}")]
    public async Task<IActionResult> TelechargerRecuPdf(int id, CancellationToken cancellationToken)
    {
        var (contenu, nomFichier) = await etatPdfService.GenererRecuPdfAsync(id, cancellationToken);
        return File(contenu, "application/pdf", nomFichier);
    }
}
