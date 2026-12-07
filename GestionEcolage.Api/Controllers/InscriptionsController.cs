// GestionEcolage.Api/Controllers/InscriptionsController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;
using GestionEcolage.Api.Entities;
using Microsoft.AspNetCore.Authorization;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/inscriptions")]
[Authorize(Roles = $"{nameof(RoleUtilisateur.Direction)},{nameof(RoleUtilisateur.Secretariat)}")]

public class InscriptionsController(
    IInscriptionService inscriptionService,
    IEcheanceService echeanceService) : ControllerBase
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

    // Génère les 10 mensualités (Septembre à Juin, payables au plus tard le 5 du mois)
    [HttpPost("{id:int}/generer-echeances")]
    public async Task<ActionResult<IReadOnlyList<EcheanceResponse>>> GenererEcheances(
        int id,
        CancellationToken cancellationToken)
    {
        var echeances = await echeanceService.GenererEcheancesPourInscriptionAsync(id, cancellationToken);
        return Ok(echeances);
    }

    // Liste les 10 échéances mensuelles d'une inscription
    [HttpGet("{id:int}/echeances")]
    public async Task<ActionResult<IReadOnlyList<EcheanceResponse>>> GetEcheances(
        int id,
        CancellationToken cancellationToken)
    {
        var echeances = await echeanceService.GetEcheancesByInscriptionAsync(id, cancellationToken);
        return Ok(echeances);
    }
}
