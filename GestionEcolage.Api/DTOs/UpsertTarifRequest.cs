// GestionEcolage.Api/DTOs/UpsertTarifRequest.cs
using System.ComponentModel.DataAnnotations;
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class UpsertTarifRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "L'identifiant de l'année scolaire est obligatoire.")]
    public int AnneeScolaireId { get; set; }

    [Required(ErrorMessage = "Le cycle scolaire est obligatoire.")]
    [EnumDataType(typeof(CycleScolaire), ErrorMessage = "Cycle invalide (PrescolairePrimaire, College, Lycee).")]
    public CycleScolaire Cycle { get; set; }

    [Range(1, 100000000, ErrorMessage = "Le montant mensuel doit être strictement positif.")]
    public decimal MontantMensuel { get; set; }
}
