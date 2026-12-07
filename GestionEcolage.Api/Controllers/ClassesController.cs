// GestionEcolage.Api/Controllers/ClassesController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/classes")]
public class ClassesController(IClasseService classeService) : ControllerBase
{
    // Crée une nouvelle classe pour une année scolaire donnée (201 Created)
    [HttpPost]
    public async Task<ActionResult<ClasseResponse>> Create(
        [FromBody] CreateClasseRequest request,
        CancellationToken cancellationToken)
    {
        var created = await classeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    // Renvoie la liste paginée des classes (filtrable par année scolaire et niveau)
    [HttpGet]
    public async Task<ActionResult<PagedResponse<ClasseResponse>>> GetAll(
        [FromQuery] ClasseListQuery query,
        CancellationToken cancellationToken)
    {
        var pagedClasses = await classeService.GetPagedAsync(query, cancellationToken);
        return Ok(pagedClasses);
    }
        // Retourne les élèves inscrits dans une classe avec leur parent principal, adresse et téléphone
    [HttpGet("{id:int}/eleves")]
    public async Task<ActionResult<IReadOnlyList<EleveClasseResponse>>> GetEleves(
        int id,
        CancellationToken cancellationToken)
    {
        var eleves = await classeService.GetElevesByClasseAsync(id, cancellationToken);
        return Ok(eleves);
    }

}
