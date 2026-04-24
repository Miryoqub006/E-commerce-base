using AutoMapper;
using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Product;
using E_commerce.Application.Services.Interfaces;
using E_commerce.Domain.Entities;
using E_commerce.Domain.Interfaces.IGenericRepositories;

namespace E_commerce.Application.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IGenericRepository<Product> _productRepo ;
    private readonly IMapper _mapper;

    public ProductService(IGenericRepository<Product> product, IMapper mapper)
    {
        _mapper = mapper;
        _productRepo = product;
    }
    public async Task<ServiceResponse> AddAsync(CreateProduct entity)
    {
        if(entity == null)
        {
            return new ServiceResponse
            {
                Success = false,
                Message = "Product data is null."
            };
        }
        var mappedData = _mapper.Map<Product>(entity);
        int result = await _productRepo.AddAsync(mappedData);
        if(result > 0)
        {
            return new ServiceResponse
            {
                Success = true,
                Message = "Product added successfully."
            };
        }
        return new ServiceResponse
        {
            Success = false,
            Message = "Failed to add product."
        };
    }

    public async Task<ServiceResponse> DeleteAsync(Guid id)
    {
      if(id == Guid.Empty)
        {
            return new ServiceResponse
            {
                Success = false,
                Message = "Invalid product ID."
            };
        }
        int result = await _productRepo.DeleteAsync(id);
        if(result > 0)
        {
            return new ServiceResponse
            {
                Success = true,
                Message = "Product deleted successfully."
            };
        }
        return new ServiceResponse
        {
            Success = false,
            Message = "Failed to delete product."
        };
    }

    public async Task<IEnumerable<GetProduct>> GetAllAsync()
    {
        var data= await _productRepo.GetAllAsync();
        if(data == null || !data.Any())
        {
            return [];
        }
        return _mapper.Map<IEnumerable<GetProduct>>(data);

    }

    public async Task<GetProduct> GetByIdAsync(Guid id)
    {
        var data = await _productRepo.GetByIdAsync(id);
        if(data == null)
        {
            return null!;
        }
        return _mapper.Map<GetProduct>(data);
    }

    public async Task<ServiceResponse> UpdateAsync(UpdateProduct entity)
    {
        var mappedData = _mapper.Map<Product>(entity);
        if(mappedData == null)
        {
            return new ServiceResponse
            {
                Success = false,
                Message = "Product data is null."
            };
        }
        int result = await _productRepo.UpdateAsync(mappedData);

        if(result > 0)
        {
            return new ServiceResponse
            {
                Success = true,
                Message = "Product updated successfully."
            };
        }
        return new ServiceResponse
        {
            Success = false,
            Message = "Failed to update product."
        };
    }
}
