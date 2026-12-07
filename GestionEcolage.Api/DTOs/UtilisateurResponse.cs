// GestionEcolage.Api/DTOs/UtilisateurResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class UtilisateurResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public RoleUtilisateur Role { get; set; }
    public bool EstActif { get; set; }
}
