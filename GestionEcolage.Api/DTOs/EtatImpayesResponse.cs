// GestionEcolage.Api/DTOs/EtatImpayesResponse.cs
namespace GestionEcolage.Api.DTOs;

public class EtatImpayesResponse
{
    public string AnneeScolaireLibelle { get; set; } = string.Empty;
    public int NombreLignes { get; set; }
    public decimal TotalImpaye { get; set; }
    public IReadOnlyList<ImpayeLigneResponse> Lignes { get; set; } = [];
}
