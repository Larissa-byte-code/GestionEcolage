// GestionEcolage.Api/Exceptions/NotFoundException.cs
namespace GestionEcolage.Api.Exceptions;

// Exception levée lorsqu'une ressource demandée n'existe pas en base (renvoie HTTP 404)
public class NotFoundException(string message) : Exception(message);
