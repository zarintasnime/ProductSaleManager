namespace ProductSaleApi.Options;

/// <summary>Bound from the <c>FileStorage</c> section of appsettings.json.</summary>
public sealed class FileStorageOptions
{
    public const string SectionName = "FileStorage";

    /// <summary>Folder under <c>wwwroot</c> where product images are written.</summary>
    public string Folder { get; set; } = "Pictures";

    public long MaxFileSizeBytes { get; set; } = 2 * 1024 * 1024;

    public string[] AllowedContentTypes { get; set; } = { "image/jpeg", "image/png", "image/webp" };

    public string[] AllowedExtensions { get; set; } = { ".jpg", ".jpeg", ".png", ".webp" };
}
