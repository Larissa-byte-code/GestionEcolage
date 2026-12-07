// GestionEcolage.Api/Controllers/ClassesController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Mvc;
using GestionEcolage.Api.Entities;
using Microsoft.AspNetCore.Authorization;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/classes")]
[Authorize(Roles = $"{nameof(RoleUtilisateur.Direction)},{nameof(RoleUtilisateur.Secretariat)}")]


public class ClassesController(
    IClasseService classeService,
    IEtatPdfService etatPdfService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ClasseResponse>> Create(
        [FromBody] CreateClasseRequest request,
        CancellationToken cancellationToken)
    {
        var created = await classeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<ClasseResponse>>> GetAll(
        [FromQuery] ClasseListQuery query,
        CancellationToken cancellationToken)
    {
        var result = await classeService.GetPagedAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}/eleves")]
    public async Task<ActionResult<IReadOnlyList<EleveClasseResponse>>> GetEleves(
        int id,
        CancellationToken cancellationToken)
    {
        var eleves = await classeService.GetElevesByClasseAsync(id, cancellationToken);
        return Ok(eleves);
    }

    // Télécharge la liste imprimable PDF des élèves d'une classe avec parent, téléphone, adresse et colonne signature
    [HttpGet("{id:int}/liste")]
    public async Task<IActionResult> TelechargerListePdf(int id, CancellationToken cancellationToken)
    {
        var (contenu, nomFichier) = await etatPdfService.GenererListeClassePdfAsync(id, cancellationToken);
        return File(contenu, "application/pdf", nomFichier);
    }
}
