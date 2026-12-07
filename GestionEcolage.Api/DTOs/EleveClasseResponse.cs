// GestionEcolage.Api/DTOs/EleveClasseResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

// Représente un élève inscrit dans une classe avec les coordonnées de son parent principal
public class EleveClasseResponse
{
    public int InscriptionId { get; set; }
    public int EleveId { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public DateOnly DateNaissance { get; set; }
    public Sexe Sexe { get; set; }
    public string? ParentPrincipalNomComplet { get; set; }
    public string? ParentPrincipalAdresse { get; set; }
    public string? ParentPrincipalTelephone { get; set; }
}
