// GestionEcolage.Api/Services/IAuditService.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.Services;

public interface IAuditService
{
    Task EnregistrerAsync(string action, string entite, string detail, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JournalAudit>> GetDerniersLogsAsync(int limite = 50, CancellationToken cancellationToken = default);
}
