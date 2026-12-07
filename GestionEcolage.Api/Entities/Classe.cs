// GestionEcolage.Api/Entities/Classe.cs
namespace GestionEcolage.Api.Entities;

public class Classe
{
    public int Id { get; set; }
    public int AnneeScolaireId { get; set; }
    public Niveau Niveau { get; set; }
    public Section Section { get; set; }

    // Navigation vers l'année scolaire parente
    public AnneeScolaire AnneeScolaire { get; set; } = null!;

    // Propriété calculée non enregistrée en base (ex: CP + A => "CPA")
    public string Nom => $"{Niveau.GetLibelle()}{Section}";
    public ICollection<Inscription> Inscriptions { get; set; } = [];
}
