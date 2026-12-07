// GestionEcolage.Api/DTOs/PagedResponse.cs
namespace GestionEcolage.Api.DTOs;

// Enveloppe générique retournée pour toutes les listes paginées
public class PagedResponse<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
