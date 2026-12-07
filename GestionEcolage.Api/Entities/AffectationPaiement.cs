// GestionEcolage.Api/Entities/AffectationPaiement.cs
namespace GestionEcolage.Api.Entities;

public class AffectationPaiement
{
    public int Id { get; set; }
    public int PaiementId { get; set; }
    public int EcheanceId { get; set; }
    public decimal MontantAffecte { get; set; }

    public Paiement Paiement { get; set; } = null!;
    public Echeance Echeance { get; set; } = null!;
}
