// GestionEcolage.Api/Exceptions/ConflictException.cs
namespace GestionEcolage.Api.Exceptions;

// Exception levée en cas de doublon ou de contrainte d'unicité violée (renvoie HTTP 409)
public class ConflictException(string message) : Exception(message);
