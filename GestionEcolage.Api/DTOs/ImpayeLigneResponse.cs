// GestionEcolage.Api/DTOs/ImpayeLigneResponse.cs
namespace GestionEcolage.Api.DTOs;

public class ImpayeLigneResponse
{
    public int EleveId { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string EleveNomComplet { get; set; } = string.Empty;
    public string ClasseNom { get; set; } = string.Empty;
    public string? ParentNomComplet { get; set; }
    public string? ParentTelephone { get; set; }
    public string LibelleEcheance { get; set; } = string.Empty;
    public DateOnly DateEcheance { get; set; }
    public decimal MontantDu { get; set; }
    public bool EstEnRetard { get; set; }
}
