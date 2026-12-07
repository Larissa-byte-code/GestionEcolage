// GestionEcolage.Api/DTOs/ClasseListQuery.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

// Hérite de PageQuery pour bénéficier automatiquement de Page et PageSize normalisés
public class ClasseListQuery : PageQuery
{
    public int? AnneeScolaireId { get; set; }
    public Niveau? Niveau { get; set; }
}
