using AutoMapper;
using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Category;
using E_commerce.Application.DTOs.Product;
using E_commerce.Application.Services.Interfaces;
using E_commerce.Domain.Entities;
using E_commerce.Domain.Interfaces.IGenericRepositories;

namespace E_commerce.Application.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly IGenericRepository<Category> _categoryRepo;
    private readonly IMapper _mapper;

    public CategoryService(IGenericRepository<Category> categoryRepo, IMapper mapper)
    {
        _mapper = mapper;
        _categoryRepo = categoryRepo;
    }
    public async Task<ServiceResponse> AddAsync(CreateCategory entity)
    {
        if (entity == null)
        {
            return new ServiceResponse
            {
                Success = false,
                Message = "Category data is null."
            };
        }
        var mappedData = _mapper.Map<Category>(entity);
        int result = await _categoryRepo.AddAsync(mappedData);
        if (result > 0)
        {
            return new ServiceResponse
            {
                Success = true,
                Message = "Category added successfully."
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
        if (id == Guid.Empty)
        {
            return new ServiceResponse
            {
                Success = false,
                Message = "Invalid product ID."
            };
        }
        int result = await _categoryRepo.DeleteAsync(id);
        if (result > 0)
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

    public async Task<IEnumerable<GetCategory>> GetAllAsync()
    {
        var data = await _categoryRepo.GetAllAsync();
        if (data == null || !data.Any())
        {
            return [];
        }
        return _mapper.Map<IEnumerable<GetCategory>>(data);

    }

    public async Task<GetCategory> GetByIdAsync(Guid id)
    {
        var data = await _categoryRepo.GetByIdAsync(id);
        if (data == null)
        {
            return null!;
        }
        return _mapper.Map<GetCategory>(data);
    }

    public async Task<ServiceResponse> UpdateAsync(UpdateCategory entity)
    {
        var mappedData = _mapper.Map<Category>(entity);
        if (mappedData == null)
        {
            return new ServiceResponse
            {
                Success = false,
                Message = "Product data is null."
            };
        }
        int result = await _categoryRepo.UpdateAsync(mappedData);

        if (result > 0)
        {
            return new ServiceResponse
            {
                Success = true,
                Message = "Category updated successfully."
            };
        }
        return new ServiceResponse
        {
            Success = false,
            Message = "Failed to update category."
        };
    }
}
