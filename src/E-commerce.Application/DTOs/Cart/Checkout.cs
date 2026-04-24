using System.ComponentModel.DataAnnotations;

namespace E_commerce.Application.DTOs.Cart;

public class Checkout
{
    [Required]
    public required Guid PaymentMethodId { get; set; }
    [Required]
    public required IEnumerable<ProcessCart> Carts { get; set; }
}
