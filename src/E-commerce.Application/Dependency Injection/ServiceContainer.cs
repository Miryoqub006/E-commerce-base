using E_commerce.Application.Mapping;
using E_commerce.Application.Services.Implementations;
using E_commerce.Application.Services.Interfaces;
using E_commerce.Application.Services.Interfaces.Authentification;
using E_commerce.Application.Services.Interfaces.Cart;
using E_commerce.Application.Validations;
using E_commerce.Application.Validations.Authentication;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace E_commerce.Application.Dependency_Injection;

public static class ServiceContainer
{
    public static IServiceCollection AddApplicationService(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingConfig>());

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();
        services.AddScoped<IValidationService, ValidationService>();
        services.AddScoped<IAuthentificationService, AuthenticationService>();
        services.AddScoped<IPaymentMethodService,PaymentMethodService>();
        services.AddScoped<ICartService,CartService>();



        return services;
    }
}
