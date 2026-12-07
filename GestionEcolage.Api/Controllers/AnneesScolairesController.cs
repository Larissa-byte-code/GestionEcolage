// GestionEcolage.Api/Controllers/AnneesScolairesController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;
using GestionEcolage.Api.Entities;
using Microsoft.AspNetCore.Authorization;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/annees-scolaires")]
[Authorize(Roles = nameof(RoleUtilisateur.Direction))]
public class AnneesScolairesController(IAnneeScolaireService anneeScolaireService) : ControllerBase
{
    // Crée une nouvelle année scolaire et renvoie 201 Created avec l'en-tête Location
    [HttpPost]
    public async Task<ActionResult<AnneeScolaireResponse>> Create(
        [FromBody] CreateAnneeScolaireRequest request,
        CancellationToken cancellationToken)
    {
        var created = await anneeScolaireService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    // Renvoie la liste des années scolaires triées par date de début décroissante
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AnneeScolaireResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var annees = await anneeScolaireService.GetAllAsync(cancellationToken);
        return Ok(annees);
    }

    // Définit l'année scolaire demandée comme année courante (204 No Content)
    [HttpPut("{id:int}/courante")]
    public async Task<IActionResult> DefinirCourante(int id, CancellationToken cancellationToken)
    {
        await anneeScolaireService.DefinirCouranteAsync(id, cancellationToken);
        return NoContent();
    }
}
