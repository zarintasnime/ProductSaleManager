using ProductSaleApi.Domain.Entities;

namespace ProductSaleApi.Contracts;

public sealed record ProductResponse
{
    public int ProductId { get; init; }

    public string ProductName { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public ProductSize Size { get; init; }

    /// <summary>Raw file name as stored on disk (null when the product has no image).</summary>
    public string? Picture { get; init; }

    /// <summary>Absolute URL the client can bind straight to an <c>&lt;img src&gt;</c>.</summary>
    public string? PictureUrl { get; init; }

    public bool OnSale { get; init; }

    /// <summary>Sum of every sale quantity recorded against this product.</summary>
    public int TotalUnitsSold { get; init; }

    public DateTime? LastSaleDate { get; init; }

    public IReadOnlyList<SaleResponse> Sales { get; init; } = Array.Empty<SaleResponse>();
}
