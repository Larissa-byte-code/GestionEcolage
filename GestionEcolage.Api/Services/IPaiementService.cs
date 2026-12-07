// GestionEcolage.Api/Services/IPaiementService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

public interface IPaiementService
{
    Task<PaiementResponse> CreateAsync(CreatePaiementRequest request, CancellationToken cancellationToken = default);
    Task<PaiementResponse> AnnulerAsync(int paiementId, AnnulerPaiementRequest request, CancellationToken cancellationToken = default);
    Task<PagedResponse<PaiementResponse>> GetPagedAsync(PaiementListQuery query, CancellationToken cancellationToken = default);
    Task<SituationFinanciereResponse> GetSituationEleveAsync(int eleveId, int? anneeScolaireId = null, CancellationToken cancellationToken = default);
    Task<SituationFinanciereResponse> GetSituationParentAsync(int parentId, int? anneeScolaireId = null, CancellationToken cancellationToken = default);
}
