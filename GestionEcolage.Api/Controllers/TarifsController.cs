// GestionEcolage.Api/Controllers/TarifsController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;
using GestionEcolage.Api.Entities;
using Microsoft.AspNetCore.Authorization;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/tarifs")]
[Authorize(Roles = nameof(RoleUtilisateur.Direction))]

public class TarifsController(ITarifService tarifService) : ControllerBase
{
    // Définit ou met à jour le montant mensuel de l'écolage pour un cycle (Primaire, Collège, Lycée)
    [HttpPut]
    public async Task<ActionResult<TarifResponse>> UpsertTarif(
        [FromBody] UpsertTarifRequest request,
        CancellationToken cancellationToken)
    {
        var tarif = await tarifService.UpsertTarifAsync(request, cancellationToken);
        return Ok(tarif);
    }

    // Liste les 3 tarifs configurés pour l'année scolaire (courante par défaut)
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TarifResponse>>> GetTarifs(
        [FromQuery] int? anneeScolaireId,
        CancellationToken cancellationToken)
    {
        var tarifs = await tarifService.GetTarifsByAnneeAsync(anneeScolaireId, cancellationToken);
        return Ok(tarifs);
    }
}
