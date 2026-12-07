// GestionEcolage.Api/Entities/Tarif.cs
namespace GestionEcolage.Api.Entities;

// Tarif mensuel de l'écolage par année scolaire et par cycle (Primaire, Collège, Lycée)
public class Tarif
{
    public int Id { get; set; }
    public int AnneeScolaireId { get; set; }
    public CycleScolaire Cycle { get; set; }
    public decimal MontantMensuel { get; set; }

    public AnneeScolaire AnneeScolaire { get; set; } = null!;
}
