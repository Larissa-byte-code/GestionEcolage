// GestionEcolage.Api/DTOs/PageQuery.cs
namespace GestionEcolage.Api.DTOs;

// Classe de base réutilisable pour toutes les listes paginées de l'application (comme dans TaskFlow)
public class PageQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    // Corrige silencieusement les valeurs invalides (< 1 -> 1)
    public int GetNormalizedPage() => Page < 1 ? 1 : Page;

    // Corrige silencieusement la taille de page (20 par défaut, 50 maximum)
    public int GetNormalizedPageSize() => PageSize < 1 ? 20 : (PageSize > 50 ? 50 : PageSize);
}
