// GestionEcolage.Api/Services/ITarifService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

public interface ITarifService
{
    Task<TarifResponse> UpsertTarifAsync(UpsertTarifRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TarifResponse>> GetTarifsByAnneeAsync(int? anneeScolaireId, CancellationToken cancellationToken = default);
}
