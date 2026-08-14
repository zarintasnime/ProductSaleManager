namespace ProductSaleApi.Domain.Entities;

/// <summary>
/// Aggregate root: a catalogue item together with its recorded sales.
/// </summary>
public class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public ProductSize Size { get; set; } = ProductSize.Medium;

    /// <summary>File name stored under <c>wwwroot/Pictures</c>. Null when no image was uploaded.</summary>
    public string? Picture { get; set; }

    public bool OnSale { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
