// GestionEcolage.Api/DTOs/AffectationPaiementResponse.cs
namespace GestionEcolage.Api.DTOs;

public class AffectationPaiementResponse
{
    public int EcheanceId { get; set; }
    public string LibelleEcheance { get; set; } = string.Empty;
    public DateOnly DateEcheance { get; set; }
    public decimal MontantAffecte { get; set; }
}
