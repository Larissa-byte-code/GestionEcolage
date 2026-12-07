// GestionEcolage.Api/DTOs/UpdateEleveRequest.cs
using System.ComponentModel.DataAnnotations;
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class UpdateEleveRequest
{
    [Required(ErrorMessage = "Le matricule est obligatoire.")]
    [MaxLength(30, ErrorMessage = "Le matricule ne peut pas dépasser 30 caractères.")]
    public string Matricule { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom de l'élève est obligatoire.")]
    [MaxLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom de l'élève est obligatoire.")]
    [MaxLength(100, ErrorMessage = "Le prénom ne peut pas dépasser 100 caractères.")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date de naissance est obligatoire.")]
    public DateOnly DateNaissance { get; set; }

    [Required(ErrorMessage = "Le sexe est obligatoire.")]
    [EnumDataType(typeof(Sexe), ErrorMessage = "Le sexe indiqué est invalide.")]
    public Sexe Sexe { get; set; }
}
