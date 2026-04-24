using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace E_commerce.Domain.Entities;

public class Product
{
    [Key]
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public string Image { get; set; }

    public int Quantity { get; set; }

    public Guid CategoryId { get; set; }

    [JsonIgnore]
    public Category Category { get; set; }

}
