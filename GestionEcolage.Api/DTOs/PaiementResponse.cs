// GestionEcolage.Api/DTOs/PaiementResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class PaiementResponse
{
    public int Id { get; set; }
    public string NumeroRecu { get; set; } = string.Empty;
    public int InscriptionId { get; set; }
    public string EleveMatricule { get; set; } = string.Empty;
    public string EleveNomComplet { get; set; } = string.Empty;
    public string ClasseNom { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public string? ParentNomComplet { get; set; }
    public decimal MontantTotal { get; set; }
    public DateTime DatePaiement { get; set; }
    public ModePaiement Mode { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public bool EstAnnule { get; set; }
    public string? MotifAnnulation { get; set; }
    public DateTime? DateAnnulation { get; set; }
    public IReadOnlyList<AffectationPaiementResponse> Affectations { get; set; } = [];
}
