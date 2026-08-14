namespace ProductSaleApi.Domain.Entities;

/// <summary>
/// A single sale line belonging to a <see cref="Product"/>.
/// </summary>
public class Sale
{
    public int SaleId { get; set; }

    public DateTime Date { get; set; }

    public int Quantity { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }
}
