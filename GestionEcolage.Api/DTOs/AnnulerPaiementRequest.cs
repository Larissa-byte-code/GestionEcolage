// GestionEcolage.Api/DTOs/AnnulerPaiementRequest.cs
using System.ComponentModel.DataAnnotations;

namespace GestionEcolage.Api.DTOs;

public class AnnulerPaiementRequest
{
    [Required(ErrorMessage = "Le motif d'annulation est obligatoire.")]
    [MinLength(5, ErrorMessage = "Veuillez préciser un motif d'annulation d'au moins 5 caractères.")]
    [MaxLength(250, ErrorMessage = "Le motif ne peut pas dépasser 250 caractères.")]
    public string MotifAnnulation { get; set; } = string.Empty;
}
