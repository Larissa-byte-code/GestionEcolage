// GestionEcolage.Api/DTOs/JournalEncaissementLigneResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class JournalEncaissementLigneResponse
{
    public int PaiementId { get; set; }
    public string NumeroRecu { get; set; } = string.Empty;
    public DateTime DatePaiement { get; set; }
    public string EleveMatricule { get; set; } = string.Empty;
    public string EleveNomComplet { get; set; } = string.Empty;
    public string ClasseNom { get; set; } = string.Empty;
    public string? ParentNomComplet { get; set; }
    public ModePaiement Mode { get; set; }
    public string? Reference { get; set; }
    public decimal MontantTotal { get; set; }
}
