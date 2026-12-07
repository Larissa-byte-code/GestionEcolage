// GestionEcolage.Api/DTOs/AnneeScolaireResponse.cs
namespace GestionEcolage.Api.DTOs;

public class AnneeScolaireResponse
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    public bool EstCourante { get; set; }
}
