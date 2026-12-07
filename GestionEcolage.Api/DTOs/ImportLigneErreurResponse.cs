// GestionEcolage.Api/DTOs/ImportLigneErreurResponse.cs
namespace GestionEcolage.Api.DTOs;

// Détail d'une erreur détectée sur une ligne précise du fichier Excel
public class ImportLigneErreurResponse
{
    public int NumeroLigne { get; set; }
    public string? Matricule { get; set; }
    public string Message { get; set; } = string.Empty;
}
