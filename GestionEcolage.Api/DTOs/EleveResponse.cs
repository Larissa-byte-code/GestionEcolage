// GestionEcolage.Api/DTOs/EleveResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class EleveResponse
{
    public int Id { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public DateOnly DateNaissance { get; set; }
    public Sexe Sexe { get; set; }
    public bool EstActif { get; set; }
}
