using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Category;
using E_commerce.Application.DTOs.Product;

namespace E_commerce.Application.Services.Interfaces;

public interface ICategoryService
{
    Task<GetCategory> GetByIdAsync(Guid id);
    Task<IEnumerable<GetCategory>> GetAllAsync();
    Task<ServiceResponse> AddAsync(CreateCategory entity);
    Task<ServiceResponse> UpdateAsync(UpdateCategory entity);
    Task<ServiceResponse> DeleteAsync(Guid id);
}
