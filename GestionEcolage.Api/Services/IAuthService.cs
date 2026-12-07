// GestionEcolage.Api/Services/IAuthService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UtilisateurResponse> CreateUtilisateurAsync(CreateUtilisateurRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UtilisateurResponse>> GetAllUtilisateursAsync(CancellationToken cancellationToken = default);
    Task InitialiserDirectionParDefautAsync(CancellationToken cancellationToken = default);
}
