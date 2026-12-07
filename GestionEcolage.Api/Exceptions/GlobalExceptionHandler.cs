// GestionEcolage.Api/Exceptions/GlobalExceptionHandler.cs
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace GestionEcolage.Api.Exceptions;

// Intercepteur global qui transforme chaque exception métier en réponse HTTP ProblemDetails
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Association de chaque type d'exception au code HTTP et au titre correspondant
        var (statusCode, title, detail) = exception switch
        {
            NotFoundException ex => (StatusCodes.Status404NotFound, "Ressource introuvable", ex.Message),
            BusinessRuleException ex => (StatusCodes.Status400BadRequest, "Règle métier non respectée", ex.Message),
            ConflictException ex => (StatusCodes.Status409Conflict, "Conflit de données", ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Erreur interne du serveur", "Une erreur inattendue est survenue.")
        };

        // Journalisation complète uniquement pour les erreurs 500 sans révéler de détails techniques au client
        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Erreur interne non gérée lors du traitement de la requête.");
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
