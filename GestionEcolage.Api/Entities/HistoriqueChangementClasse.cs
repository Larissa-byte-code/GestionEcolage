// GestionEcolage.Api/Entities/HistoriqueChangementClasse.cs
namespace GestionEcolage.Api.Entities;

// Trace chaque changement de classe d'un élève au cours de la même année scolaire
public class HistoriqueChangementClasse
{
    public int Id { get; set; }
    public int InscriptionId { get; set; }
    public int AncienneClasseId { get; set; }
    public int NouvelleClasseId { get; set; }
    public DateTime DateChangement { get; set; }
    public string? Motif { get; set; }

    public Inscription Inscription { get; set; } = null!;
    public Classe AncienneClasse { get; set; } = null!;
    public Classe NouvelleClasse { get; set; } = null!;
}
