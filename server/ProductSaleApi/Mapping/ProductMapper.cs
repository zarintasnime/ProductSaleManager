using ProductSaleApi.Contracts;
using ProductSaleApi.Domain.Entities;
using ProductSaleApi.Services;

namespace ProductSaleApi.Mapping;

/// <summary>
/// Entity to DTO translation lives here so controllers stay thin and entities never
/// leak out of the API (which is what caused the circular-reference JSON in the first place).
/// </summary>
public sealed class ProductMapper
{
    private readonly IImageUrlResolver _imageUrlResolver;

    public ProductMapper(IImageUrlResolver imageUrlResolver)
    {
        _imageUrlResolver = imageUrlResolver;
    }

    public ProductResponse ToResponse(Product product)
    {
        var sales = product.Sales
            .OrderByDescending(sale => sale.Date)
            .Select(sale => ToResponse(sale))
            .ToList();

        return new ProductResponse
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Price = product.Price,
            Size = product.Size,
            Picture = product.Picture,
            PictureUrl = _imageUrlResolver.Resolve(product.Picture),
            OnSale = product.OnSale,
            TotalUnitsSold = sales.Sum(sale => sale.Quantity),
            LastSaleDate = sales.Count == 0 ? null : sales[0].Date,
            Sales = sales
        };
    }

    public static SaleResponse ToResponse(Sale sale) => new()
    {
        SaleId = sale.SaleId,
        Date = sale.Date,
        Quantity = sale.Quantity
    };
}
