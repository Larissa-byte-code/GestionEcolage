// GestionEcolage.Api/Services/IEcheanceService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

public interface IEcheanceService
{
    Task<IReadOnlyList<EcheanceResponse>> GenererEcheancesPourInscriptionAsync(
        int inscriptionId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EcheanceResponse>> GetEcheancesByInscriptionAsync(
        int inscriptionId,
        CancellationToken cancellationToken = default);
}
