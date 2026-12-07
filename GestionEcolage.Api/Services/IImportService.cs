// GestionEcolage.Api/Services/IImportService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

public interface IImportService
{
    Task<ImportElevesResponse> ImporterElevesAsync(
        Stream fichierExcel,
        string nomFichier,
        int? anneeScolaireId,
        bool simuler,
        CancellationToken cancellationToken = default);

    byte[] GenererModeleExcel();
}
