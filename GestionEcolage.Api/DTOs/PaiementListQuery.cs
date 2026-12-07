// GestionEcolage.Api/DTOs/PaiementListQuery.cs
namespace GestionEcolage.Api.DTOs;

public class PaiementListQuery : PageQuery
{
    public int? ClasseId { get; set; }
    public DateOnly? DateDebut { get; set; }
    public DateOnly? DateFin { get; set; }
    public bool InclureAnnules { get; set; } = false;
}
