// GestionEcolage.Api/DTOs/RattacherParentRequest.cs
using System.ComponentModel.DataAnnotations;
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class RattacherParentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant du parent est obligatoire.")]
    public int ParentId { get; set; }

    [Required(ErrorMessage = "Le lien de parenté est obligatoire.")]
    [EnumDataType(typeof(LienParente), ErrorMessage = "Le lien de parenté indiqué est invalide.")]
    public LienParente Lien { get; set; }

    public bool EstContactPrincipal { get; set; }
}
