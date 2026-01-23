using Microsoft.AspNetCore.Mvc;
using Project.Service.Entities;
using Project.Service.Services;
using Project.WebAPI.Dtos.Common;
using Project.WebAPI.Dtos.Products;

namespace Project.WebAPI.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<ProductDto>>> Get(
        [FromQuery] int? categoryId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] bool? isActive,
        [FromQuery] bool? inStock,
        [FromQuery] string? sortBy, // "price" | "name" | "createdAt" (+ optional "-")
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        ProductQuery query = new()
        {
            CategoryId = categoryId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            IsActive = isActive,
            InStock = inStock,
            SortBy = sortBy,
            Page = page,
            PageSize = pageSize
        };

        var result = await _service.GetAsync(query, ct);

        return Ok(new PagedResultDto<ProductDto>
        {
            Items = result.Items.Select(ToDto).ToList(),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken ct)
    {
        var entity = await _service.GetByIdAsync(id, ct);
        return entity is null ? NotFound() : Ok(ToDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto dto, CancellationToken ct)
    {
        var entity = new Product
        {
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _service.CreateAsync(entity, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToDto(created));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto, CancellationToken ct)
    {
        var updated = new Product
        {
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            IsActive = dto.IsActive
        };

        var ok = await _service.UpdateAsync(id, updated, ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await _service.DeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }

    private static ProductDto ToDto(Product p) =>
        new(p.Id, p.CategoryId, p.Name, p.Price, p.StockQuantity, p.IsActive, p.CreatedAt);
}