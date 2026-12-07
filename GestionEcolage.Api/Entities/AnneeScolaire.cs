// GestionEcolage.Api/Entities/AnneeScolaire.cs
namespace GestionEcolage.Api.Entities;

public class AnneeScolaire
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    public bool EstCourante { get; set; }

    public ICollection<Classe> Classes { get; set; } = [];
    public ICollection<Inscription> Inscriptions { get; set; } = [];
    public ICollection<Tarif> Tarifs { get; set; } = [];
}
