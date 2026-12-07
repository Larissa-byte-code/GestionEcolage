// GestionEcolage.Api/Services/AuthService.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GestionEcolage.Api.Data;
using GestionEcolage.Api.DTOs;
using GestionEcolage.Api.Entities;
using GestionEcolage.Api.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GestionEcolage.Api.Services;

public class AuthService(AppDbContext db, IConfiguration configuration) : IAuthService
{
    private readonly PasswordHasher<Utilisateur> _passwordHasher = new();

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var emailNormalise = request.Email.Trim().ToLowerInvariant();
        var utilisateur = await db.Utilisateurs
            .FirstOrDefaultAsync(u => u.Email == emailNormalise, cancellationToken);

        if (utilisateur is null || !utilisateur.EstActif)
        {
            throw new BusinessRuleException("Identifiants invalides ou compte désactivé.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(
            utilisateur,
            utilisateur.MotDePasseHash,
            request.MotDePasse);

        if (verification == PasswordVerificationResult.Failed)
        {
            throw new BusinessRuleException("Identifiants invalides ou compte désactivé.");
        }

        var jwtKey = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("La clé secrète Jwt:Key n'est pas configurée.");
        var issuer = configuration["Jwt:Issuer"] ?? "GestionEcolage.Api";
        var audience = configuration["Jwt:Audience"] ?? "GestionEcolage.Client";

        var expiration = DateTime.UtcNow.AddHours(8);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
            new(ClaimTypes.Email, utilisateur.Email),
            new(ClaimTypes.Name, utilisateur.NomComplet),
            new(ClaimTypes.Role, utilisateur.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiration,
            signingCredentials: creds);

        return new LoginResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpirationUtc = expiration,
            UtilisateurId = utilisateur.Id,
            Email = utilisateur.Email,
            NomComplet = utilisateur.NomComplet,
            Role = utilisateur.Role
        };
    }

    public async Task<UtilisateurResponse> CreateUtilisateurAsync(
        CreateUtilisateurRequest request,
        CancellationToken cancellationToken = default)
    {
        var emailNormalise = request.Email.Trim().ToLowerInvariant();
        var existe = await db.Utilisateurs.AnyAsync(u => u.Email == emailNormalise, cancellationToken);
        if (existe)
        {
            throw new ConflictException($"Un utilisateur avec l'adresse '{emailNormalise}' existe déjà.");
        }

        var utilisateur = new Utilisateur
        {
            Email = emailNormalise,
            NomComplet = request.NomComplet.Trim(),
            Role = request.Role,
            EstActif = true
        };
        utilisateur.MotDePasseHash = _passwordHasher.HashPassword(utilisateur, request.MotDePasse);

        db.Utilisateurs.Add(utilisateur);
        await db.SaveChangesAsync(cancellationToken);

        return new UtilisateurResponse
        {
            Id = utilisateur.Id,
            Email = utilisateur.Email,
            NomComplet = utilisateur.NomComplet,
            Role = utilisateur.Role,
            EstActif = utilisateur.EstActif
        };
    }

    public async Task<IReadOnlyList<UtilisateurResponse>> GetAllUtilisateursAsync(CancellationToken cancellationToken = default)
    {
        return await db.Utilisateurs
            .AsNoTracking()
            .OrderBy(u => u.Role)
            .ThenBy(u => u.NomComplet)
            .Select(u => new UtilisateurResponse
            {
                Id = u.Id,
                Email = u.Email,
                NomComplet = u.NomComplet,
                Role = u.Role,
                EstActif = u.EstActif
            })
            .ToListAsync(cancellationToken);
    }

    public async Task InitialiserDirectionParDefautAsync(CancellationToken cancellationToken = default)
    {
        if (await db.Utilisateurs.AnyAsync(cancellationToken))
        {
            return;
        }

        var admin = new Utilisateur
        {
            Email = "direction@ecole.mg",
            NomComplet = "Direction Générale",
            Role = RoleUtilisateur.Direction,
            EstActif = true
        };
        admin.MotDePasseHash = _passwordHasher.HashPassword(admin, "Direction2026!");

        db.Utilisateurs.Add(admin);
        await db.SaveChangesAsync(cancellationToken);
    }
}
