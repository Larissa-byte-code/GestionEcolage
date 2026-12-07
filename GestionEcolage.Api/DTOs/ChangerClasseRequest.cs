// GestionEcolage.Api/DTOs/ChangerClasseRequest.cs
using System.ComponentModel.DataAnnotations;

namespace GestionEcolage.Api.DTOs;

public class ChangerClasseRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant de la nouvelle classe est obligatoire.")]
    public int NouvelleClasseId { get; set; }

    [MaxLength(250, ErrorMessage = "Le motif ne peut pas dépasser 250 caractères.")]
    public string? Motif { get; set; }
}
