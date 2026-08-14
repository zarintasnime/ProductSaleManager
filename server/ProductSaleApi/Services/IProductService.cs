using ProductSaleApi.Contracts;

namespace ProductSaleApi.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? search, bool? onSale, CancellationToken cancellationToken = default);

    Task<ProductResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default);

    Task<ProductResponse> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<UploadResponse> UploadImageAsync(int id, IFormFile file, CancellationToken cancellationToken = default);

    Task<ProductResponse> RemoveImageAsync(int id, CancellationToken cancellationToken = default);

    Task<ProductStatsResponse> GetStatsAsync(CancellationToken cancellationToken = default);
}
