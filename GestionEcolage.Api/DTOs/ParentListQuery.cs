// GestionEcolage.Api/DTOs/ParentListQuery.cs
namespace GestionEcolage.Api.DTOs;

public class ParentListQuery : PageQuery
{
    public string? Recherche { get; set; }
}
