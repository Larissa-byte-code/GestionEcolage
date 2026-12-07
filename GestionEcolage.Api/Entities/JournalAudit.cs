// GestionEcolage.Api/Entities/JournalAudit.cs
namespace GestionEcolage.Api.Entities;

public class JournalAudit
{
    public int Id { get; set; }
    public int? UtilisateurId { get; set; }
    public string UtilisateurEmail { get; set; } = string.Empty;
    public DateTime DateUtc { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Entite { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
}
