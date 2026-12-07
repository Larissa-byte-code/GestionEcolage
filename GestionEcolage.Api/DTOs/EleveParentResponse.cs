// GestionEcolage.Api/DTOs/EleveParentResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class EleveParentResponse
{
    public int EleveId { get; set; }
    public int ParentId { get; set; }
    public string ParentNomComplet { get; set; } = string.Empty;
    public string ParentTelephone { get; set; } = string.Empty;
    public string ParentAdresse { get; set; } = string.Empty;
    public LienParente Lien { get; set; }
    public bool EstContactPrincipal { get; set; }
}
