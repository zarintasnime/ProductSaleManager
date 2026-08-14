using Microsoft.EntityFrameworkCore;
using ProductSaleApi.Contracts;
using ProductSaleApi.Domain.Entities;
using ProductSaleApi.Domain.Exceptions;
using ProductSaleApi.Mapping;
using ProductSaleApi.Persistence;

namespace ProductSaleApi.Services;

/// <summary>
/// All product/sale business rules. Controllers only translate HTTP to these calls.
/// </summary>
public sealed class ProductService : IProductService
{
    private readonly ProductDbContext _dbContext;
    private readonly IFileStorage _fileStorage;
    private readonly ProductMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        ProductDbContext dbContext,
        IFileStorage fileStorage,
        ProductMapper mapper,
        ILogger<ProductService> logger)
    {
        _dbContext = dbContext;
        _fileStorage = fileStorage;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(
        string? search,
        bool? onSale,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Sales)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(product => product.ProductName.Contains(term));
        }

        if (onSale.HasValue)
        {
            query = query.Where(product => product.OnSale == onSale.Value);
        }

        var products = await query
            .OrderBy(product => product.ProductName)
            .ToListAsync(cancellationToken);

        return products.Select(_mapper.ToResponse).ToList();
    }

    public async Task<ProductResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products
            .AsNoTracking()
            .Include(entity => entity.Sales)
            .FirstOrDefaultAsync(entity => entity.ProductId == id, cancellationToken);

        if (product is null)
        {
            throw NotFoundException.For("Product", id);
        }

        return _mapper.ToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            ProductName = request.ProductName.Trim(),
            Price = request.Price,
            Size = request.Size,
            OnSale = request.OnSale,
            Picture = null,
            Sales = request.Sales
                .Select(sale => new Sale { Date = sale.Date.Date, Quantity = sale.Quantity })
                .ToList()
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created product {ProductId}", product.ProductId);

        return _mapper.ToResponse(product);
    }

    public async Task<ProductResponse> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products
            .Include(entity => entity.Sales)
            .FirstOrDefaultAsync(entity => entity.ProductId == id, cancellationToken);

        if (product is null)
        {
            throw NotFoundException.For("Product", id);
        }

        product.ProductName = request.ProductName.Trim();
        product.Price = request.Price;
        product.Size = request.Size;
        product.OnSale = request.OnSale;

        SyncSales(product, request.Sales);

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated product {ProductId}", product.ProductId);

        return _mapper.ToResponse(product);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(entity => entity.ProductId == id, cancellationToken);

        if (product is null)
        {
            throw NotFoundException.For("Product", id);
        }

        var picture = product.Picture;

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Only touch the disk once the row is really gone.
        _fileStorage.Delete(picture);

        _logger.LogInformation("Deleted product {ProductId}", id);
    }

    public async Task<UploadResponse> UploadImageAsync(int id, IFormFile file, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(entity => entity.ProductId == id, cancellationToken);

        if (product is null)
        {
            throw NotFoundException.For("Product", id);
        }

        var previousPicture = product.Picture;
        var fileName = await _fileStorage.SaveAsync(file, cancellationToken);

        product.Picture = fileName;
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (!string.Equals(previousPicture, fileName, StringComparison.OrdinalIgnoreCase))
        {
            _fileStorage.Delete(previousPicture);
        }

        return new UploadResponse
        {
            FileName = fileName,
            Url = _mapper.ToResponse(product).PictureUrl ?? string.Empty
        };
    }

    public async Task<ProductResponse> RemoveImageAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products
            .Include(entity => entity.Sales)
            .FirstOrDefaultAsync(entity => entity.ProductId == id, cancellationToken);

        if (product is null)
        {
            throw NotFoundException.For("Product", id);
        }

        var picture = product.Picture;
        product.Picture = null;

        await _dbContext.SaveChangesAsync(cancellationToken);
        _fileStorage.Delete(picture);

        return _mapper.ToResponse(product);
    }

    public async Task<ProductStatsResponse> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        var products = await _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Sales)
            .ToListAsync(cancellationToken);

        if (products.Count == 0)
        {
            return new ProductStatsResponse();
        }

        var topSeller = products
            .OrderByDescending(product => product.Sales.Sum(sale => sale.Quantity))
            .First();

        return new ProductStatsResponse
        {
            TotalProducts = products.Count,
            OnSaleProducts = products.Count(product => product.OnSale),
            TotalUnitsSold = products.Sum(product => product.Sales.Sum(sale => sale.Quantity)),
            InventoryValue = products.Sum(product => product.Price),
            AveragePrice = Math.Round(products.Average(product => product.Price), 2),
            TopSellingProduct = topSeller.ProductName
        };
    }

    /// <summary>
    /// Reconciles the incoming sale lines with what is already stored:
    /// missing ids are deleted, known ids are updated, new lines are inserted.
    /// </summary>
    private void SyncSales(Product product, IReadOnlyList<SaleRequest> incoming)
    {
        var keptIds = incoming
            .Where(sale => sale.SaleId.HasValue && sale.SaleId.Value > 0)
            .Select(sale => sale.SaleId!.Value)
            .ToHashSet();

        var removed = product.Sales
            .Where(sale => !keptIds.Contains(sale.SaleId))
            .ToList();

        foreach (var sale in removed)
        {
            product.Sales.Remove(sale);
            _dbContext.Sales.Remove(sale);
        }

        foreach (var incomingSale in incoming)
        {
            var existing = incomingSale.SaleId.HasValue
                ? product.Sales.FirstOrDefault(sale => sale.SaleId == incomingSale.SaleId.Value)
                : null;

            if (existing is null)
            {
                product.Sales.Add(new Sale
                {
                    Date = incomingSale.Date.Date,
                    Quantity = incomingSale.Quantity
                });
            }
            else
            {
                existing.Date = incomingSale.Date.Date;
                existing.Quantity = incomingSale.Quantity;
            }
        }
    }
}
