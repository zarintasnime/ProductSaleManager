namespace ProductSaleApi.Contracts;

public sealed record UploadResponse
{
    public string FileName { get; init; } = string.Empty;

    public string Url { get; init; } = string.Empty;
}
