// GestionEcolage.Api/Exceptions/BusinessRuleException.cs
namespace GestionEcolage.Api.Exceptions;

// Exception levée lorsqu'une règle métier est violée (renvoie HTTP 400)
public class BusinessRuleException(string message) : Exception(message);
