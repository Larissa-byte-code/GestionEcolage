// GestionEcolage.Api/Program.cs
using System.Text;
using System.Text.Json.Serialization;
using GestionEcolage.Api.Data;
using GestionEcolage.Api.Exceptions;
using GestionEcolage.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// 1. Base de données SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Contrôleurs et sérialisation des énumérations en texte JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    });

// 3. Authentification JWT Bearer (clé lue depuis UserSecrets / configuration)
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("La clé secrète 'Jwt:Key' est manquante dans la configuration.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "GestionEcolage.Api";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "GestionEcolage.Client";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

// 4. Autorisation globale : aucune route accessible sans jeton (sauf [AllowAnonymous])
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// 5. Gestion globale des exceptions et accès au contexte HTTP courant
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddHttpContextAccessor();

// 6. Services métier
builder.Services.AddScoped<IAnneeScolaireService, AnneeScolaireService>();
builder.Services.AddScoped<IClasseService, ClasseService>();
builder.Services.AddScoped<IEleveService, EleveService>();
builder.Services.AddScoped<IParentService, ParentService>();
builder.Services.AddScoped<IInscriptionService, InscriptionService>();
builder.Services.AddScoped<IImportService, ImportService>();
builder.Services.AddScoped<ITarifService, TarifService>();
builder.Services.AddScoped<IEcheanceService, EcheanceService>();
builder.Services.AddScoped<IPaiementService, PaiementService>();
builder.Services.AddScoped<IEtatPdfService, EtatPdfService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontEndPolicy", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "http://localhost:4200",
                "http://localhost:5173",
                "http://localhost:8080")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders("Content-Disposition");
    });
});

var app = builder.Build();

// 7. Création automatique du compte initial Direction si la table Utilisateurs est vide
using (var scope = app.Services.CreateScope())
{
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    await authService.InitialiserDirectionParDefautAsync();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("FrontEndPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
