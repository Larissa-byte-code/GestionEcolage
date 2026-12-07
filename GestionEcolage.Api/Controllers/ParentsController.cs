// GestionEcolage.Api/Controllers/ParentsController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/parents")]
public class ParentsController(
    IParentService parentService,
    IPaiementService paiementService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ParentResponse>> Create(
        [FromBody] CreateParentRequest request,
        CancellationToken cancellationToken)
    {
        var created = await parentService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<ParentResponse>>> GetAll(
        [FromQuery] ParentListQuery query,
        CancellationToken cancellationToken)
    {
        var result = await parentService.GetPagedAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ParentResponse>> Update(
        int id,
        [FromBody] UpdateParentRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await parentService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpGet("{id:int}/situation")]
    public async Task<ActionResult<SituationFinanciereResponse>> GetSituation(
        int id,
        [FromQuery] int? anneeScolaireId,
        CancellationToken cancellationToken)
    {
        var situation = await paiementService.GetSituationParentAsync(id, anneeScolaireId, cancellationToken);
        return Ok(situation);
    }
}
