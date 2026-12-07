// GestionEcolage.Api/Program.cs

using System.Text.Json.Serialization;
using GestionEcolage.Api.Data;
using GestionEcolage.Api.Exceptions;
using GestionEcolage.Api.Services;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;


var builder = WebApplication.CreateBuilder(args);

// 1. Configuration de la connexion SQL Server via Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Configuration des contrôleurs et conversion automatique des énumérations en texte JSON
// (allowIntegerValues: false refuse les entiers bruts dans les requêtes JSON et renvoie 400 Bad Request)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    });

// 3. Enregistrement du gestionnaire global d'exceptions et du format standard ProblemDetails
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// 4. Enregistrement des services métier dans le conteneur d'injection de dépendances (Scoped)
builder.Services.AddScoped<IAnneeScolaireService, AnneeScolaireService>();
builder.Services.AddScoped<IClasseService, ClasseService>();
builder.Services.AddScoped<IEleveService, EleveService>();
builder.Services.AddScoped<IParentService, ParentService>();
builder.Services.AddScoped<IInscriptionService, InscriptionService>();
builder.Services.AddScoped<IImportService, ImportService>();

builder.Services.AddScoped<ITarifService, TarifService>();
builder.Services.AddScoped<IEcheanceService, EcheanceService>();
builder.Services.AddScoped<IEtatPdfService, EtatPdfService>();

builder.Services.AddScoped<IPaiementService, PaiementService>();


var app = builder.Build();

// 5. Activation du middleware de gestion globale des exceptions (intercepte NotFoundException, ConflictException, etc.)
app.UseExceptionHandler();

app.UseHttpsRedirection();

// 6. Mapping des routes définies dans les contrôleurs ([ApiController])
app.MapControllers();

app.Run();
