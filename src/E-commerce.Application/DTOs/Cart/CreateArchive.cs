using System.ComponentModel.DataAnnotations;

namespace E_commerce.Application.DTOs.Cart;

public class CreateArchive
{
    [Required]
    public Guid ProductId { get; set; }
    [Required]
    public int Quantity { get; set; }
    [Required]
    public Guid UserId { get; set; }
}
