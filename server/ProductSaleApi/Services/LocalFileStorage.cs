using Microsoft.Extensions.Options;
using ProductSaleApi.Domain.Exceptions;
using ProductSaleApi.Options;

namespace ProductSaleApi.Services;

/// <summary>Writes uploads to <c>wwwroot/{Folder}</c> and serves them as static files.</summary>
public sealed class LocalFileStorage : IFileStorage
{
    private readonly IWebHostEnvironment _environment;
    private readonly FileStorageOptions _options;
    private readonly ILogger<LocalFileStorage> _logger;

    public LocalFileStorage(
        IWebHostEnvironment environment,
        IOptions<FileStorageOptions> options,
        ILogger<LocalFileStorage> logger)
    {
        _environment = environment;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new ValidationException("No file was uploaded.");
        }

        if (file.Length > _options.MaxFileSizeBytes)
        {
            var limitMb = _options.MaxFileSizeBytes / (1024d * 1024d);
            throw new ValidationException($"File is too large. The limit is {limitMb:0.#} MB.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!_options.AllowedContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase) ||
            !_options.AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            var allowed = string.Join(", ", _options.AllowedExtensions);
            throw new ValidationException($"Unsupported file type. Allowed extensions: {allowed}.");
        }

        var folder = GetFolderPath();
        Directory.CreateDirectory(folder);

        // Never trust the client file name - generate our own to avoid path traversal.
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(folder, fileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        _logger.LogInformation("Stored upload {FileName} ({Bytes} bytes)", fileName, file.Length);

        return fileName;
    }

    public void Delete(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        // Guard against "../.." style values that may have reached the database.
        var safeName = Path.GetFileName(fileName);
        var fullPath = Path.Combine(GetFolderPath(), safeName);

        try
        {
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
        catch (IOException exception)
        {
            // A locked file must never block the business operation that triggered the delete.
            _logger.LogWarning(exception, "Could not delete image {FileName}", safeName);
        }
    }

    private string GetFolderPath()
    {
        var webRoot = string.IsNullOrEmpty(_environment.WebRootPath)
            ? Path.Combine(_environment.ContentRootPath, "wwwroot")
            : _environment.WebRootPath;

        return Path.Combine(webRoot, _options.Folder);
    }
}
