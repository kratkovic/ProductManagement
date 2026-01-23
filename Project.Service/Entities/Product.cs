using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Service.Entities;

public class Product
{
    public int Id { get; set; }

    [Required]
    public int CategoryId { get; set; }
    public ProductCategory Category { get; set; } = null!;

    [Required, StringLength(200)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 999999999)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}