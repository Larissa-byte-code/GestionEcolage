// GestionEcolage.Api/Controllers/AuthController.cs
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionEcolage.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    IAuthService authService,
    IAuditService auditService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(request, cancellationToken);
        return Ok(response);
    }

    [Authorize(Roles = nameof(RoleUtilisateur.Direction))]
    [HttpPost("utilisateurs")]
    public async Task<ActionResult<UtilisateurResponse>> CreateUtilisateur(
        [FromBody] CreateUtilisateurRequest request,
        CancellationToken cancellationToken)
    {
        var created = await authService.CreateUtilisateurAsync(request, cancellationToken);
        await auditService.EnregistrerAsync(
            "UTILISATEUR_CREE",
            "Utilisateur",
            $"Création du compte {created.Email} avec le rôle {created.Role}",
            cancellationToken);
        return Created($"/api/auth/utilisateurs/{created.Id}", created);
    }

    [Authorize(Roles = nameof(RoleUtilisateur.Direction))]
    [HttpGet("utilisateurs")]
    public async Task<ActionResult<IReadOnlyList<UtilisateurResponse>>> GetUtilisateurs(
        CancellationToken cancellationToken)
    {
        var liste = await authService.GetAllUtilisateursAsync(cancellationToken);
        return Ok(liste);
    }

    [Authorize(Roles = nameof(RoleUtilisateur.Direction))]
    [HttpGet("audit")]
    public async Task<ActionResult<IReadOnlyList<JournalAudit>>> GetAudit(
        [FromQuery] int limite = 50,
        CancellationToken cancellationToken = default)
    {
        var logs = await auditService.GetDerniersLogsAsync(limite, cancellationToken);
        return Ok(logs);
    }
}
