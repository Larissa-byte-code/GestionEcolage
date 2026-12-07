// GestionEcolage.Api/DTOs/CreateClasseRequest.cs
using System.ComponentModel.DataAnnotations;
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class CreateClasseRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant de l'année scolaire est obligatoire et doit être positif.")]
    public int AnneeScolaireId { get; set; }

    [Required(ErrorMessage = "Le niveau scolaire est obligatoire.")]
    [EnumDataType(typeof(Niveau), ErrorMessage = "Le niveau scolaire indiqué est invalide.")]
    public Niveau Niveau { get; set; }

    [Required(ErrorMessage = "La section est obligatoire.")]
    [EnumDataType(typeof(Section), ErrorMessage = "La section indiquée est invalide.")]
    public Section Section { get; set; }
}
