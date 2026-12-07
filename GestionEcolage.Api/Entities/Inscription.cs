// GestionEcolage.Api/Entities/Inscription.cs
namespace GestionEcolage.Api.Entities;

public class Inscription
{
    public int Id { get; set; }
    public int EleveId { get; set; }
    public int ClasseId { get; set; }
    public int AnneeScolaireId { get; set; }
    public DateOnly DateInscription { get; set; }

    public Eleve Eleve { get; set; } = null!;
    public Classe Classe { get; set; } = null!;
    public AnneeScolaire AnneeScolaire { get; set; } = null!;
    public ICollection<HistoriqueChangementClasse> ChangementsClasse { get; set; } = [];
    public ICollection<Echeance> Echeances { get; set; } = [];
    public ICollection<Paiement> Paiements { get; set; } = [];
}
