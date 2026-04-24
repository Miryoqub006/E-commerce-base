using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Product;

namespace E_commerce.Application.Services.Interfaces;

public interface IProductService
{
    Task<GetProduct> GetByIdAsync(Guid id);
    Task<IEnumerable<GetProduct>> GetAllAsync();
    Task<ServiceResponse> AddAsync(CreateProduct entity);
    Task<ServiceResponse> UpdateAsync(UpdateProduct entity);
    Task<ServiceResponse> DeleteAsync(Guid id);
}
