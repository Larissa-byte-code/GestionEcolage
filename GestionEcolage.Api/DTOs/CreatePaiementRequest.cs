// GestionEcolage.Api/DTOs/CreatePaiementRequest.cs
using System.ComponentModel.DataAnnotations;
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class CreatePaiementRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant de l'inscription est obligatoire.")]
    public int InscriptionId { get; set; }

    // Optionnel : si non renseigné, le contact principal de l'élève est automatiquement associé
    public int? ParentId { get; set; }

    // Nombre de mois complets à régler (1 mois ou plusieurs mois d'avance)
    [Range(1, 10, ErrorMessage = "Le nombre de mois doit être compris entre 1 et 10.")]
    public int NombreMois { get; set; } = 1;

    [Required(ErrorMessage = "Le mode de paiement est obligatoire.")]
    [EnumDataType(typeof(ModePaiement), ErrorMessage = "Mode invalide (Especes ou MobileMoney).")]
    public ModePaiement Mode { get; set; }

    // Obligatoire pour Mobile Money (référence MVola, Orange Money ou Airtel Money)
    [MaxLength(100, ErrorMessage = "La référence ne peut pas dépasser 100 caractères.")]
    public string? Reference { get; set; }

    [MaxLength(250, ErrorMessage = "Les notes ne peuvent pas dépasser 250 caractères.")]
    public string? Notes { get; set; }
}
