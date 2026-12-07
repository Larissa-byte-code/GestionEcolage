// GestionEcolage.Api/Entities/Utilisateur.cs
namespace GestionEcolage.Api.Entities;

public class Utilisateur
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public string MotDePasseHash { get; set; } = string.Empty;
    public RoleUtilisateur Role { get; set; }
    public bool EstActif { get; set; } = true;
}
