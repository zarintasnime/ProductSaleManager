namespace ProductSaleApi.Contracts;

/// <summary>Uniform error envelope returned by every failing endpoint.</summary>
public sealed record ApiErrorResponse
{
    public int Status { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public IReadOnlyDictionary<string, string[]>? Errors { get; init; }

    public string? TraceId { get; init; }
}
