// GestionEcolage.Api/DTOs/CreateUtilisateurRequest.cs
using System.ComponentModel.DataAnnotations;
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class CreateUtilisateurRequest
{
    [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format d'adresse e-mail invalide.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [MaxLength(150)]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [MinLength(8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
    public string MotDePasse { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le rôle est obligatoire.")]
    [EnumDataType(typeof(RoleUtilisateur), ErrorMessage = "Rôle invalide (Direction, Secretariat, Caissier).")]
    public RoleUtilisateur Role { get; set; }
}
