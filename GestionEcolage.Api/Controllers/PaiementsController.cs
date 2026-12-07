// GestionEcolage.Api/Controllers/PaiementsController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/paiements")]
public class PaiementsController(IPaiementService paiementService) : ControllerBase
{
    [HttpPost]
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
    public async Task<ActionResult<PaiementResponse>> Annuler(
        int id,
        [FromBody] AnnulerPaiementRequest request,
        CancellationToken cancellationToken)
    {
        var annule = await paiementService.AnnulerAsync(id, request, cancellationToken);
        return Ok(annule);
    }
}
