using System.ComponentModel.DataAnnotations;

namespace E_commerce.Application.DTOs.Category;

public class BaseCategoryDto
{
    [Required]
    public string Name { get; set; }
    public string Description { get; set; }
    public string Image { get; set; }
}