// GestionEcolage.Api/Services/IAnneeScolaireService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

// Contrat définissant les opérations disponibles pour la gestion des années scolaires
public interface IAnneeScolaireService
{
    Task<AnneeScolaireResponse> CreateAsync(CreateAnneeScolaireRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AnneeScolaireResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task DefinirCouranteAsync(int id, CancellationToken cancellationToken = default);
}
