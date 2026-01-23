using System.ComponentModel.DataAnnotations;

namespace Project.WebAPI.Dtos.Products;

public record ProductDto(
    int Id,
    int CategoryId,
    string Name,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt
);

public class CreateProductDto
{
    [Required]
    public int CategoryId { get; set; }

    [Required, StringLength(200)]
    public string Name { get; set; } = null!;

    [Range(0, 999999999)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateProductDto
{
    [Required]
    public int CategoryId { get; set; }

    [Required, StringLength(200)]
    public string Name { get; set; } = null!;

    [Range(0, 999999999)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public bool IsActive { get; set; }
}

