// GestionEcolage.Api/Services/ParentService.cs
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Services;

public class ParentService(AppDbContext db) : IParentService
{
    public async Task<ParentResponse> CreateAsync(CreateParentRequest request, CancellationToken cancellationToken = default)
    {
        var parent = new Parent
        {
            Nom = request.Nom.Trim(),
            Prenom = request.Prenom.Trim(),
            Adresse = request.Adresse.Trim(),
            Telephone = request.Telephone.Trim(),
            Telephone2 = string.IsNullOrWhiteSpace(request.Telephone2) ? null : request.Telephone2.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim()
        };

        db.Parents.Add(parent);
        await db.SaveChangesAsync(cancellationToken);

        return MapToResponse(parent);
    }

    public async Task<PagedResponse<ParentResponse>> GetPagedAsync(ParentListQuery query, CancellationToken cancellationToken = default)
    {
        var page = query.GetNormalizedPage();
        var pageSize = query.GetNormalizedPageSize();

        var requete = db.Parents.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Recherche))
        {
            var motif = $"%{query.Recherche.Trim()}%";
            requete = requete.Where(p =>
                EF.Functions.Like(p.Nom, motif) ||
                EF.Functions.Like(p.Prenom, motif) ||
                EF.Functions.Like(p.Telephone, motif));
        }

        var requeteProjetee = requete
            .OrderBy(p => p.Nom)
            .ThenBy(p => p.Prenom)
            .Select(p => new ParentResponse
            {
                Id = p.Id,
                Nom = p.Nom,
                Prenom = p.Prenom,
                Adresse = p.Adresse,
                Telephone = p.Telephone,
                Telephone2 = p.Telephone2,
                Email = p.Email
            });

        return await requeteProjetee.ToPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<ParentResponse> UpdateAsync(int id, UpdateParentRequest request, CancellationToken cancellationToken = default)
    {
        var parent = await db.Parents.FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Le parent avec l'identifiant {id} est introuvable.");

        parent.Nom = request.Nom.Trim();
        parent.Prenom = request.Prenom.Trim();
        parent.Adresse = request.Adresse.Trim();
        parent.Telephone = request.Telephone.Trim();
        parent.Telephone2 = string.IsNullOrWhiteSpace(request.Telephone2) ? null : request.Telephone2.Trim();
        parent.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();

        await db.SaveChangesAsync(cancellationToken);

        return MapToResponse(parent);
    }

    private static ParentResponse MapToResponse(Parent p) => new()
    {
        Id = p.Id,
        Nom = p.Nom,
        Prenom = p.Prenom,
        Adresse = p.Adresse,
        Telephone = p.Telephone,
        Telephone2 = p.Telephone2,
        Email = p.Email
    };
}
