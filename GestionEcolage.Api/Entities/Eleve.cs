// GestionEcolage.Api/Entities/Eleve.cs
namespace GestionEcolage.Api.Entities;

public class Eleve
{
    public int Id { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public DateOnly DateNaissance { get; set; }
    public Sexe Sexe { get; set; }
    public bool EstActif { get; set; } = true;

    public ICollection<EleveParent> Parents { get; set; } = [];
    public ICollection<Inscription> Inscriptions { get; set; } = [];
}
