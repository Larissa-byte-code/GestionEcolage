// GestionEcolage.Api/Services/IParentService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

public interface IParentService
{
    Task<ParentResponse> CreateAsync(CreateParentRequest request, CancellationToken cancellationToken = default);
    Task<PagedResponse<ParentResponse>> GetPagedAsync(ParentListQuery query, CancellationToken cancellationToken = default);
    Task<ParentResponse> UpdateAsync(int id, UpdateParentRequest request, CancellationToken cancellationToken = default);
}
