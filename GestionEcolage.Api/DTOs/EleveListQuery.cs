// GestionEcolage.Api/DTOs/EleveListQuery.cs
namespace GestionEcolage.Api.DTOs;

public class EleveListQuery : PageQuery
{
    public string? Recherche { get; set; }
    public bool? EstActif { get; set; }
}
