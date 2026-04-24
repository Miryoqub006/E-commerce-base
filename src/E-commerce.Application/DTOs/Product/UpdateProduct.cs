using System.ComponentModel.DataAnnotations;

namespace E_commerce.Application.DTOs.Product;
public class UpdateProduct: BaseProductDto
{
    [Required]
    public Guid Id { get; set; }
}
