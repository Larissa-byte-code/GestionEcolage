// GestionEcolage.Api/Entities/Parent.cs
namespace GestionEcolage.Api.Entities;

public class Parent
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string? Telephone2 { get; set; }
    public string? Email { get; set; }

    public ICollection<EleveParent> Enfants { get; set; } = [];
}
