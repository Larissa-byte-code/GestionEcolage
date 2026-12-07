// GestionEcolage.Api/Services/IEleveService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

public interface IEleveService
{
    Task<EleveResponse> CreateAsync(CreateEleveRequest request, CancellationToken cancellationToken = default);
    Task<PagedResponse<EleveResponse>> GetPagedAsync(EleveListQuery query, CancellationToken cancellationToken = default);
    Task<EleveResponse> UpdateAsync(int id, UpdateEleveRequest request, CancellationToken cancellationToken = default);
    Task ArchiverAsync(int id, CancellationToken cancellationToken = default);
    Task<EleveParentResponse> RattacherParentAsync(int eleveId, RattacherParentRequest request, CancellationToken cancellationToken = default);
}
