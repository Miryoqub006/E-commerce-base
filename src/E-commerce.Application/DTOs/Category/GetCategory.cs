using E_commerce.Application.DTOs.Product;

namespace E_commerce.Application.DTOs.Category;

public class GetCategory : BaseCategoryDto
{
    public Guid Id { get; set; }

    public ICollection<GetProduct>? Products { get; set; }   
}
