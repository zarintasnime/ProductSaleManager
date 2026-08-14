using System.ComponentModel.DataAnnotations;
using ProductSaleApi.Domain.Entities;

namespace ProductSaleApi.Contracts;

/// <summary>Payload used for both create and update. Sales are replaced wholesale.</summary>
public sealed record ProductRequest
{
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Product name must be 2-80 characters.")]
    public string ProductName { get; init; } = string.Empty;

    [Range(0.01, 9_999_999, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; init; }

    [EnumDataType(typeof(ProductSize), ErrorMessage = "Size must be 1 (Small), 2 (Medium) or 3 (Large).")]
    public ProductSize Size { get; init; } = ProductSize.Medium;

    public bool OnSale { get; init; }

    public IReadOnlyList<SaleRequest> Sales { get; init; } = Array.Empty<SaleRequest>();
}
