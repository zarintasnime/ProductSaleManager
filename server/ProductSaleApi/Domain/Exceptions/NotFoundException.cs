namespace ProductSaleApi.Domain.Exceptions;

/// <summary>Thrown when a requested resource does not exist. Mapped to HTTP 404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public static NotFoundException For(string resource, object key)
        => new($"{resource} with id '{key}' was not found.");
}
