using System.ComponentModel.DataAnnotations;

namespace Project.WebAPI.Dtos.Categories;

public record CategoryDto(int Id, string Name, string? Description);

public class CreateCategoryDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }
}

public class UpdateCategoryDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }
}