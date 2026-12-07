// GestionEcolage.Api/Entities/Paiement.cs
namespace GestionEcolage.Api.Entities;

public class Paiement
{
    public int Id { get; set; }
    // Format sans trou par année scolaire : AAAA-NNNNNN (ex: 2026-000001)
    public string NumeroRecu { get; set; } = string.Empty;
    public int InscriptionId { get; set; }
    public int? ParentId { get; set; }
    public decimal MontantTotal { get; set; }
    public DateTime DatePaiement { get; set; }
    public ModePaiement Mode { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }

    // Annulation tracée (jamais de suppression physique)
    public bool EstAnnule { get; set; }
    public string? MotifAnnulation { get; set; }
    public DateTime? DateAnnulation { get; set; }

    public Inscription Inscription { get; set; } = null!;
    public Parent? Parent { get; set; }
    public ICollection<AffectationPaiement> Affectations { get; set; } = [];
}
