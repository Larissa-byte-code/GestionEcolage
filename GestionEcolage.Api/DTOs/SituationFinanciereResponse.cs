// GestionEcolage.Api/DTOs/SituationFinanciereResponse.cs
namespace GestionEcolage.Api.DTOs;

public class SituationFinanciereResponse
{
    public string AnneeScolaireLibelle { get; set; } = string.Empty;
    public decimal TotalDu { get; set; }
    public decimal TotalPaye { get; set; }
    public decimal ResteAPayer { get; set; }
    public int NombreEcheancesImpayees { get; set; }
    public int NombreEcheancesEnRetard { get; set; }
}
