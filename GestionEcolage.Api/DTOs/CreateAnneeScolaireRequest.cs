// GestionEcolage.Api/DTOs/CreateAnneeScolaireRequest.cs
using System.ComponentModel.DataAnnotations;

namespace GestionEcolage.Api.DTOs;

public class CreateAnneeScolaireRequest
{
    [Required(ErrorMessage = "Le libellé de l'année scolaire est obligatoire.")]
    [RegularExpression(@"^\d{4}-\d{4}$", ErrorMessage = "Le libellé doit respecter le format AAAA-AAAA (ex: 2026-2027).")]
    public string Libelle { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date de début est obligatoire.")]
    public DateOnly DateDebut { get; set; }

    [Required(ErrorMessage = "La date de fin est obligatoire.")]
    public DateOnly DateFin { get; set; }
}
