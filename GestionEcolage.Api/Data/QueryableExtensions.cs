// GestionEcolage.Api/Data/QueryableExtensions.cs
using GestionEcolage.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Data;

public static class QueryableExtensions
{
    // Exécute le comptage total et la récupération d'une page de résultats sur n'importe quel IQueryable
    public static async Task<PagedResponse<T>> ToPagedAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }
}
