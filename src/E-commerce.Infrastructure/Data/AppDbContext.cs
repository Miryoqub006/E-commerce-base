using E_commerce.Domain.Entities;
using E_commerce.Domain.Entities.Auth;
using E_commerce.Domain.Entities.Cart;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_commerce.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions options) : base(options) { }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<Archive> Archives { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); 

        builder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = "1", 
                Name = "Admin",
                NormalizedName = "ADMIN"
            },
            new IdentityRole
            {
                Id = "2",
                Name = "User",
                NormalizedName = "USER"
            }
        );
        builder.Entity<PaymentMethod>().HasData(
            new PaymentMethod
            {
                Id = Guid.NewGuid(),
                Name = "Credit Card"
            },
            new PaymentMethod
            {
                Id = Guid.NewGuid(),
                Name = "PayPal"
            }
        );
    }

}
