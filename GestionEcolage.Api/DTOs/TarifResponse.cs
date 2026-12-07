// GestionEcolage.Api/DTOs/TarifResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class TarifResponse
{
    public int Id { get; set; }
    public int AnneeScolaireId { get; set; }
    public CycleScolaire Cycle { get; set; }
    public string CycleLibelle { get; set; } = string.Empty;
    public decimal MontantMensuel { get; set; }
}
