using System.ComponentModel.DataAnnotations;

namespace E_commerce.Domain.Entities;
public class Category
{
    [Key]

    public Guid Id { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }
    public string Image { get; set; }

    public ICollection<Product> Products { get; set; }

}