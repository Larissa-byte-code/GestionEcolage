// GestionEcolage.Api/Entities/Echeance.cs
namespace GestionEcolage.Api.Entities;

// Mensualité d'écolage (Septembre à Juin), payable au plus tard le 5 du mois
public class Echeance
{
    public int Id { get; set; }
    public int InscriptionId { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public int Mois { get; set; }
    public int Annee { get; set; }
    public decimal MontantDu { get; set; }
    public decimal MontantPaye { get; set; }
    public DateOnly DateEcheance { get; set; }
    public StatutEcheance Statut { get; set; } = StatutEcheance.Impayee;

    public decimal ResteAPayer => MontantDu - MontantPaye;

    public Inscription Inscription { get; set; } = null!;
}
