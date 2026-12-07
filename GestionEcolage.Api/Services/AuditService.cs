// GestionEcolage.Api/Services/AuditService.cs
using System.Security.Claims;
using GestionEcolage.Api.Data;
using GestionEcolage.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Services;

public class AuditService(AppDbContext db, IHttpContextAccessor httpContextAccessor) : IAuditService
{
    public async Task EnregistrerAsync(
        string action,
        string entite,
        string detail,
        CancellationToken cancellationToken = default)
    {
        var user = httpContextAccessor.HttpContext?.User;
        var idClaim = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        int? utilisateurId = int.TryParse(idClaim, out var parsedId) ? parsedId : null;
        var email = user?.FindFirstValue(ClaimTypes.Email) ?? "systeme@ecole.mg";

        db.JournauxAudit.Add(new JournalAudit
        {
            UtilisateurId = utilisateurId,
            UtilisateurEmail = email,
            DateUtc = DateTime.UtcNow,
            Action = action,
            Entite = entite,
            Detail = detail
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<JournalAudit>> GetDerniersLogsAsync(
        int limite = 50,
        CancellationToken cancellationToken = default)
    {
        return await db.JournauxAudit
            .AsNoTracking()
            .OrderByDescending(j => j.DateUtc)
            .Take(Math.Clamp(limite, 1, 200))
            .ToListAsync(cancellationToken);
    }
}
