// GestionEcolage.Api/DTOs/JournalEncaissementsResponse.cs
namespace GestionEcolage.Api.DTOs;

public class JournalEncaissementsResponse
{
    public DateOnly? DateDebut { get; set; }
    public DateOnly? DateFin { get; set; }
    public int NombreRecus { get; set; }
    public decimal TotalEspeces { get; set; }
    public decimal TotalMobileMoney { get; set; }
    public decimal TotalGeneral { get; set; }
    public IReadOnlyList<JournalEncaissementLigneResponse> Lignes { get; set; } = [];
}
