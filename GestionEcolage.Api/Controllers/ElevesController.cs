// GestionEcolage.Api/Controllers/ElevesController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;
using GestionEcolage.Api.Entities;
using Microsoft.AspNetCore.Authorization;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/eleves")]
[Authorize(Roles = $"{nameof(RoleUtilisateur.Direction)},{nameof(RoleUtilisateur.Secretariat)}")]
public class ElevesController(
    IEleveService eleveService,
    IPaiementService paiementService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EleveResponse>> Create(
        [FromBody] CreateEleveRequest request,
        CancellationToken cancellationToken)
    {
        var created = await eleveService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<EleveResponse>>> GetAll(
        [FromQuery] EleveListQuery query,
        CancellationToken cancellationToken)
    {
        var result = await eleveService.GetPagedAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EleveResponse>> Update(
        int id,
        [FromBody] UpdateEleveRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await eleveService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpPut("{id:int}/archiver")]
    public async Task<IActionResult> Archiver(int id, CancellationToken cancellationToken)
    {
        await eleveService.ArchiverAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:int}/parents")]
    public async Task<ActionResult<EleveParentResponse>> RattacherParent(
        int id,
        [FromBody] RattacherParentRequest request,
        CancellationToken cancellationToken)
    {
        var lien = await eleveService.RattacherParentAsync(id, request, cancellationToken);
        return Created($"/api/eleves/{id}/parents/{lien.ParentId}", lien);
    }

    [HttpGet("{id:int}/situation")]
    [Authorize]
    public async Task<ActionResult<SituationFinanciereResponse>> GetSituation(
        int id,
        [FromQuery] int? anneeScolaireId,
        CancellationToken cancellationToken)
    {
        var situation = await paiementService.GetSituationEleveAsync(id, anneeScolaireId, cancellationToken);
        return Ok(situation);
    }
}
