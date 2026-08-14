using Microsoft.Extensions.Options;
using ProductSaleApi.Options;

namespace ProductSaleApi.Services;

public sealed class ImageUrlResolver : IImageUrlResolver
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly FileStorageOptions _options;

    public ImageUrlResolver(IHttpContextAccessor httpContextAccessor, IOptions<FileStorageOptions> options)
    {
        _httpContextAccessor = httpContextAccessor;
        _options = options.Value;
    }

    public string? Resolve(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        var request = _httpContextAccessor.HttpContext?.Request;
        var relative = $"/{_options.Folder}/{fileName}";

        return request is null
            ? relative
            : $"{request.Scheme}://{request.Host}{relative}";
    }
}
