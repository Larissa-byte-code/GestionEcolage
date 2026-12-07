// GestionEcolage.Api/Services/IInscriptionService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

public interface IInscriptionService
{
    Task<InscriptionResponse> CreateAsync(CreateInscriptionRequest request, CancellationToken cancellationToken = default);
    Task<InscriptionResponse> ChangerClasseAsync(int inscriptionId, ChangerClasseRequest request, CancellationToken cancellationToken = default);
}
