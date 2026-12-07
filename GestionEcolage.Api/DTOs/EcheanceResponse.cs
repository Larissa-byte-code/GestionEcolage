// GestionEcolage.Api/DTOs/EcheanceResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class EcheanceResponse
{
    public int Id { get; set; }
    public int InscriptionId { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public int Mois { get; set; }
    public int Annee { get; set; }
    public decimal MontantDu { get; set; }
    public decimal MontantPaye { get; set; }
    public decimal ResteAPayer { get; set; }
    public DateOnly DateEcheance { get; set; }
    public StatutEcheance Statut { get; set; }
}
