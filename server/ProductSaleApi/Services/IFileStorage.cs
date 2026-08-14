namespace ProductSaleApi.Services;

/// <summary>
/// Abstraction over where product images live. The local disk implementation can be
/// swapped for blob/S3 storage without touching the service or controller layer.
/// </summary>
public interface IFileStorage
{
    Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);

    void Delete(string? fileName);
}
