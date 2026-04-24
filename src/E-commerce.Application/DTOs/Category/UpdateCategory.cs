using System.ComponentModel.DataAnnotations;

namespace E_commerce.Application.DTOs.Category;

public class UpdateCategory : BaseCategoryDto
{
    [Required]
    public Guid Id { get; set; }
}
