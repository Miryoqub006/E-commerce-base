using System.ComponentModel.DataAnnotations;

namespace E_commerce.Domain.Entities.Cart;

public class PaymentMethod
{
    [Key]
    public Guid Id { get; set; } 
    public string Name { get; set; }
}
