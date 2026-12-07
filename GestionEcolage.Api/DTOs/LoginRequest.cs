// GestionEcolage.Api/DTOs/LoginRequest.cs
using System.ComponentModel.DataAnnotations;

namespace GestionEcolage.Api.DTOs;

public class LoginRequest
{
    [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format d'adresse e-mail invalide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    public string MotDePasse { get; set; } = string.Empty;
}
