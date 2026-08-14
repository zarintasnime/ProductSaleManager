namespace ProductSaleApi.Domain.Exceptions;

/// <summary>Thrown when a request is well formed but breaks a business rule. Mapped to HTTP 400.</summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message)
    {
    }
}
