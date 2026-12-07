// GestionEcolage.Api/DTOs/ImportLigneApercuResponse.cs
namespace GestionEcolage.Api.DTOs;

// Aperçu d'une ligne valide prêt à être importée (affiché en mode simulation)
public class ImportLigneApercuResponse
{
    public int NumeroLigne { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string EleveNomComplet { get; set; } = string.Empty;
    public string ClasseNom { get; set; } = string.Empty;
    public string ParentNomComplet { get; set; } = string.Empty;
    public string ParentTelephone { get; set; } = string.Empty;
}
