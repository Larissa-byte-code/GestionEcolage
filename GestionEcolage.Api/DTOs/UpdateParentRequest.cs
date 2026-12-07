// GestionEcolage.Api/DTOs/UpdateParentRequest.cs
using System.ComponentModel.DataAnnotations;

namespace GestionEcolage.Api.DTOs;

public class UpdateParentRequest
{
    [Required(ErrorMessage = "Le nom du parent est obligatoire.")]
    [MaxLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom du parent est obligatoire.")]
    [MaxLength(100, ErrorMessage = "Le prénom ne peut pas dépasser 100 caractères.")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse est obligatoire.")]
    [MaxLength(250, ErrorMessage = "L'adresse ne peut pas dépasser 250 caractères.")]
    public string Adresse { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro de téléphone principal est obligatoire.")]
    [MaxLength(30, ErrorMessage = "Le téléphone ne peut pas dépasser 30 caractères.")]
    public string Telephone { get; set; } = string.Empty;

    [MaxLength(30, ErrorMessage = "Le second téléphone ne peut pas dépasser 30 caractères.")]
    public string? Telephone2 { get; set; }

    [EmailAddress(ErrorMessage = "Le format de l'adresse e-mail est invalide.")]
    [MaxLength(150, ErrorMessage = "L'e-mail ne peut pas dépasser 150 caractères.")]
    public string? Email { get; set; }
}
