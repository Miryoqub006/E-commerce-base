using E_commerce.Domain.Entities.Cart;
using E_commerce.Domain.Interfaces.Cart;
using E_commerce.Infrastructure.Data;

namespace E_commerce.Infrastructure.Repositories.Cart;

public class CartRepository : ICart
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<int> SaveCheckOutAsync(IEnumerable<Archive> archives)
    {
        _context.Archives.AddRange(archives);
        return await _context.SaveChangesAsync();
    }
}
