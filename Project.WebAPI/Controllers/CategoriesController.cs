using Microsoft.AspNetCore.Mvc;
using Project.Service.Entities;
using Project.Service.Services;
using Project.WebAPI.Dtos.Categories;
using Project.WebAPI.Dtos.Common;

namespace Project.WebAPI.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<CategoryDto>>> Get(
        [FromQuery] string? search,
        [FromQuery] string? sortBy,           // npr: "name" ili "-name"
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        CategoryQuery query = new CategoryQuery
        {
            Search = search,
            SortBy = sortBy,
            Page = page,
            PageSize = pageSize
        };

        var result = await _service.GetAsync(query, ct);

        return Ok(new PagedResultDto<CategoryDto>
        {
            Items = result.Items.Select(ToDto).ToList(),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
    {
        var entity = await _service.GetByIdAsync(id, ct);
        return entity is null ? NotFound() : Ok(ToDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryDto dto, CancellationToken ct)
    {
        var entity = new ProductCategory
        {
            Name = dto.Name,
            Description = dto.Description
        };

        var created = await _service.CreateAsync(entity, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToDto(created));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto, CancellationToken ct)
    {
        var updated = new ProductCategory
        {
            Name = dto.Name,
            Description = dto.Description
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

    private static CategoryDto ToDto(ProductCategory c) => new(c.Id, c.Name, c.Description);
}