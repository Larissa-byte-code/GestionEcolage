// GestionEcolage.Api/DTOs/ClasseResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class ClasseResponse
{
    public int Id { get; set; }
    public int AnneeScolaireId { get; set; }
    public Niveau Niveau { get; set; }
    public string NiveauLibelle { get; set; } = string.Empty;
    public Section Section { get; set; }
    public string Nom { get; set; } = string.Empty;
}
