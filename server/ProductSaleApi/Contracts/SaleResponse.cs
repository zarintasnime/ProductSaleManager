namespace ProductSaleApi.Contracts;

public sealed record SaleResponse
{
    public int SaleId { get; init; }

    public DateTime Date { get; init; }

    public int Quantity { get; init; }
}
