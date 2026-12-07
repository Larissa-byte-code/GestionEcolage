// GestionEcolage.Api/DTOs/ParentResponse.cs
namespace GestionEcolage.Api.DTOs;

public class ParentResponse
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string? Telephone2 { get; set; }
    public string? Email { get; set; }
}
