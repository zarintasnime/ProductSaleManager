using System.ComponentModel.DataAnnotations;

namespace ProductSaleApi.Contracts;

public sealed record SaleRequest
{
    /// <summary>Null or 0 for a brand new sale line; an existing id updates that line.</summary>
    public int? SaleId { get; init; }

    [Required]
    public DateTime Date { get; init; }

    [Range(1, 1_000_000, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; init; }
}
