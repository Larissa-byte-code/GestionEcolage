// GestionEcolage.Api/DTOs/CreateInscriptionRequest.cs
using System.ComponentModel.DataAnnotations;

namespace GestionEcolage.Api.DTOs;

public class CreateInscriptionRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant de l'élève est obligatoire.")]
    public int EleveId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant de la classe est obligatoire.")]
    public int ClasseId { get; set; }

    [Required(ErrorMessage = "La date d'inscription est obligatoire.")]
    public DateOnly DateInscription { get; set; }
}
