// GestionEcolage.Api/DTOs/InscriptionResponse.cs
namespace GestionEcolage.Api.DTOs;

public class InscriptionResponse
{
    public int Id { get; set; }
    public int EleveId { get; set; }
    public string EleveMatricule { get; set; } = string.Empty;
    public string EleveNomComplet { get; set; } = string.Empty;
    public int ClasseId { get; set; }
    public string ClasseNom { get; set; } = string.Empty;
    public int AnneeScolaireId { get; set; }
    public string AnneeScolaireLibelle { get; set; } = string.Empty;
    public DateOnly DateInscription { get; set; }
}
