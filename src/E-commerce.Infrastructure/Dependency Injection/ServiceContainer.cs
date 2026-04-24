using E_commerce.Application.Services.Interfaces.Cart;
using E_commerce.Application.Services.Interfaces.Logging;
using E_commerce.Domain.Entities;
using E_commerce.Domain.Entities.Auth;
using E_commerce.Domain.Interfaces.Authentification;
using E_commerce.Domain.Interfaces.Cart;
using E_commerce.Domain.Interfaces.IGenericRepositories;
using E_commerce.Infrastructure.Data;
using E_commerce.Infrastructure.Middleware;
using E_commerce.Infrastructure.Repositories.Authentification;
using E_commerce.Infrastructure.Repositories.Cart;
using E_commerce.Infrastructure.Repositories.GenericRspositores;
using E_commerce.Infrastructure.Service;
using EntityFramework.Exceptions.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace E_commerce.Infrastructure.Dependency_Injection;

public static class ServiceContainer
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = "DefaultConnection";

        services.AddDbContext<AppDbContext>
            (
              options =>
              options.UseSqlServer
             (
                configuration.GetConnectionString(connectionString),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure();
                    sqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                }
             ).UseExceptionProcessor(),
               ServiceLifetime.Scoped
            );
        services.AddScoped<IGenericRepository<Product>, GenericRepositories<Product>>();
        services.AddScoped<IGenericRepository<Category>, GenericRepositories<Category>>();
        services.AddScoped(typeof(IAppLogger<>), typeof(SerilogLoggerAdapter<>));

        services.AddDefaultIdentity<AppUser>(options =>
        {
            options.SignIn.RequireConfirmedEmail = false;
            options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequiredUniqueChars = 1;
        }).AddRoles<IdentityRole>()
          .AddEntityFrameworkStores<AppDbContext>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.SaveToken  = true;
            TokenValidationParameters tokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidAudience = configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration!["Jwt:Key"]!)),
                ClockSkew = TimeSpan.Zero
            };
            options.TokenValidationParameters = tokenValidationParameters;
        });

        services.AddScoped<ITokenManagement, TokenManagement>();
        services.AddScoped<IUserManagement, UserManagement>();
        services.AddScoped<IRoleManagement, RoleManagement>();
        services.AddScoped<IPaymentMethod, PaymentMethodRepository>();
        services.AddScoped<IPaymentSerivce, StripePaymentService>();
        services.AddScoped<ICart, CartRepository>();

        Stripe.StripeConfiguration.ApiKey = configuration["Stripe:SecretKey"];

        return services;

    }
    public static IApplicationBuilder UseInfrasturctureService(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        return app;
    }
}
