using ProductSaleApi.Domain.Entities;

namespace ProductSaleApi.Persistence.Seed;

/// <summary>
/// Deterministic demo data used by EF Core's <c>HasData</c>.
/// Values are hard coded on purpose - a randomised seed makes EF Core believe
/// the model changed on every run and produces an endless stream of migrations.
/// Anonymous objects (instead of entities) keep navigation properties out of the seed,
/// which is what <c>HasData</c> expects.
/// </summary>
public static class SeedData
{
    public static readonly object[] Products =
    {
        new { ProductId = 1, ProductName = "MacBook Air 13\" M1",     Price = 114900m, Size = ProductSize.Small,  Picture = "macbook-air-m1.jpg",   OnSale = true },
        new { ProductId = 2, ProductName = "GemiBook Pro 14",         Price = 46500m,  Size = ProductSize.Medium, Picture = "gemibook-pro-14.png",  OnSale = false },
        new { ProductId = 3, ProductName = "HP Pavilion Gaming 15",   Price = 98500m,  Size = ProductSize.Large,  Picture = "hp-pavilion-15.jpg",   OnSale = true },
        new { ProductId = 4, ProductName = "Dell Inspiron 14 2-in-1", Price = 87900m,  Size = ProductSize.Medium, Picture = "dell-inspiron-14.jpg", OnSale = false },
        new { ProductId = 5, ProductName = "Vortex Tower Desktop PC", Price = 62000m,  Size = ProductSize.Large,  Picture = "vortex-tower-pc.jpg",  OnSale = false },
        new { ProductId = 6, ProductName = "Fusion All-in-One 24\"",  Price = 74500m,  Size = ProductSize.Large,  Picture = "fusion-aio-24.png",    OnSale = true }
    };

    public static readonly object[] Sales =
    {
        new { SaleId = 1,  ProductId = 1, Date = new DateTime(2026, 1, 14), Quantity = 18 },
        new { SaleId = 2,  ProductId = 1, Date = new DateTime(2026, 3, 2),  Quantity = 25 },
        new { SaleId = 3,  ProductId = 1, Date = new DateTime(2026, 6, 21), Quantity = 31 },
        new { SaleId = 4,  ProductId = 2, Date = new DateTime(2026, 2, 8),  Quantity = 12 },
        new { SaleId = 5,  ProductId = 2, Date = new DateTime(2026, 5, 17), Quantity = 9 },
        new { SaleId = 6,  ProductId = 3, Date = new DateTime(2026, 1, 30), Quantity = 22 },
        new { SaleId = 7,  ProductId = 3, Date = new DateTime(2026, 4, 11), Quantity = 27 },
        new { SaleId = 8,  ProductId = 3, Date = new DateTime(2026, 7, 5),  Quantity = 34 },
        new { SaleId = 9,  ProductId = 4, Date = new DateTime(2026, 3, 25), Quantity = 15 },
        new { SaleId = 10, ProductId = 4, Date = new DateTime(2026, 6, 9),  Quantity = 20 },
        new { SaleId = 11, ProductId = 5, Date = new DateTime(2026, 2, 19), Quantity = 7 },
        new { SaleId = 12, ProductId = 5, Date = new DateTime(2026, 7, 22), Quantity = 11 },
        new { SaleId = 13, ProductId = 6, Date = new DateTime(2026, 4, 28), Quantity = 16 },
        new { SaleId = 14, ProductId = 6, Date = new DateTime(2026, 7, 30), Quantity = 24 }
    };
}
