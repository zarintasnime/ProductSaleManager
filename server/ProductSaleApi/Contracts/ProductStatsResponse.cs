namespace ProductSaleApi.Contracts;

/// <summary>Aggregated numbers powering the dashboard cards.</summary>
public sealed record ProductStatsResponse
{
    public int TotalProducts { get; init; }

    public int OnSaleProducts { get; init; }

    public int TotalUnitsSold { get; init; }

    public decimal InventoryValue { get; init; }

    public decimal AveragePrice { get; init; }

    public string? TopSellingProduct { get; init; }
}
