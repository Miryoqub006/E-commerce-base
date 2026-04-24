using System.ComponentModel.DataAnnotations;

namespace E_commerce.Application.DTOs.Product;

public class BaseProductDto
{
    [Required]
    public string Name { get; set; }

    [Required]
    public string Description { get; set; }

    [Required]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    public string Image { get; set; }

    [Required]
    public int Quantity { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

}
