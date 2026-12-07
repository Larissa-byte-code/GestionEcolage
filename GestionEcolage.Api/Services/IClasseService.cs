// GestionEcolage.Api/Services/IClasseService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

// Contrat définissant les opérations disponibles pour la gestion des classes
public interface IClasseService
{
    Task<ClasseResponse> CreateAsync(CreateClasseRequest request, CancellationToken cancellationToken = default);
    Task<PagedResponse<ClasseResponse>> GetPagedAsync(ClasseListQuery query, CancellationToken cancellationToken = default);
     Task<IReadOnlyList<EleveClasseResponse>> GetElevesByClasseAsync(int classeId, CancellationToken cancellationToken = default);
}
