using AutoMapper;
using E_commerce.Application.DTOs.Cart;
using E_commerce.Application.DTOs.Category;
using E_commerce.Application.DTOs.Identity;
using E_commerce.Application.DTOs.Product;
using E_commerce.Application.Services.Implementations;
using E_commerce.Domain.Entities;
using E_commerce.Domain.Entities.Auth;
using E_commerce.Domain.Entities.Cart;

namespace E_commerce.Application.Mapping;

public class MappingConfig : Profile
{
    public MappingConfig()
    {
        CreateMap<CreateCategory, Category>();
        CreateMap<CreateProduct, Product>();

        CreateMap<Category, GetCategory>();
        CreateMap<Product, GetProduct>();

        CreateMap<CreateUser, AppUser>();
        CreateMap<LoginUser, AppUser>();

        CreateMap<PaymentMethod, GetPaymentMethod>();

        CreateMap<CreateArchive, Archive>();
    }
}
