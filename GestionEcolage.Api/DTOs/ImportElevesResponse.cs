// GestionEcolage.Api/DTOs/ImportElevesResponse.cs
namespace GestionEcolage.Api.DTOs;

// Rapport complet retourné après simulation ou import réel
public class ImportElevesResponse
{
    public bool ModeSimulation { get; set; }
    public bool ImportEffectue { get; set; }
    public string AnneeScolaireLibelle { get; set; } = string.Empty;
    public int TotalLignesLues { get; set; }
    public int LignesValidesCount { get; set; }
    public int LignesEnErreurCount { get; set; }
    public IReadOnlyList<ImportLigneApercuResponse> ApercuValides { get; set; } = [];
    public IReadOnlyList<ImportLigneErreurResponse> Erreurs { get; set; } = [];
}
