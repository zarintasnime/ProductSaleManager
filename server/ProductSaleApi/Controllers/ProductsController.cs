using Microsoft.AspNetCore.Mvc;
using ProductSaleApi.Contracts;
using ProductSaleApi.Services;

namespace ProductSaleApi.Controllers;

[ApiController]
[Route("api/products")]
[Produces("application/json")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>Returns every product with its sale history.</summary>
    /// <param name="search">Optional case-insensitive product name filter.</param>
    /// <param name="onSale">Optional filter: only products currently on sale (or only those that are not).</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] bool? onSale,
        CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(search, onSale, cancellationToken);
        return Ok(products);
    }

    /// <summary>Aggregated catalogue metrics used by the dashboard.</summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ProductStatsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductStatsResponse>> GetStats(CancellationToken cancellationToken)
    {
        var stats = await _productService.GetStatsAsync(cancellationToken);
        return Ok(stats);
    }

    /// <summary>Returns a single product with its sale history.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await _productService.GetByIdAsync(id, cancellationToken);
        return Ok(product);
    }

    /// <summary>Creates a product together with its initial sale lines.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductResponse>> Create(
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _productService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
    }

    /// <summary>Updates a product. Sale lines are reconciled: missing ids are deleted.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> Update(
        int id,
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _productService.UpdateAsync(id, request, cancellationToken);
        return Ok(product);
    }

    /// <summary>Deletes a product, its sale lines and its image file.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _productService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>Uploads (or replaces) the product image. JPEG, PNG and WebP up to 2 MB.</summary>
    [HttpPost("{id:int}/image")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(UploadResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UploadResponse>> UploadImage(
        int id,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var response = await _productService.UploadImageAsync(id, file, cancellationToken);
        return Ok(response);
    }

    /// <summary>Removes the product image and deletes the file from disk.</summary>
    [HttpDelete("{id:int}/image")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> RemoveImage(int id, CancellationToken cancellationToken)
    {
        var product = await _productService.RemoveImageAsync(id, cancellationToken);
        return Ok(product);
    }
}
