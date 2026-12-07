// GestionEcolage.Api/Controllers/InscriptionsController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/inscriptions")]
public class InscriptionsController(IInscriptionService inscriptionService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<InscriptionResponse>> Create(
        [FromBody] CreateInscriptionRequest request,
        CancellationToken cancellationToken)
    {
        var created = await inscriptionService.CreateAsync(request, cancellationToken);
        return Created($"/api/inscriptions/{created.Id}", created);
    }

    [HttpPut("{id:int}/classe")]
    public async Task<ActionResult<InscriptionResponse>> ChangerClasse(
        int id,
        [FromBody] ChangerClasseRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await inscriptionService.ChangerClasseAsync(id, request, cancellationToken);
        return Ok(updated);
    }
}
