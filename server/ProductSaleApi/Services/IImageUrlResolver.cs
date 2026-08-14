namespace ProductSaleApi.Services;

/// <summary>Turns a stored file name into an absolute URL the browser can request.</summary>
public interface IImageUrlResolver
{
    string? Resolve(string? fileName);
}
