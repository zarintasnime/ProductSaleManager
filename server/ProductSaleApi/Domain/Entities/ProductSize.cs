namespace ProductSaleApi.Domain.Entities;

/// <summary>
/// Physical footprint of a product. Persisted as <c>int</c> so the
/// numeric contract stays stable for API clients.
/// </summary>
public enum ProductSize
{
    Small = 1,
    Medium = 2,
    Large = 3
}
