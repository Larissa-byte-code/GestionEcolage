// GestionEcolage.Api/DTOs/LoginResponse.cs
using GestionEcolage.Api.Entities;

namespace GestionEcolage.Api.DTOs;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpirationUtc { get; set; }
    public int UtilisateurId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public RoleUtilisateur Role { get; set; }
}
