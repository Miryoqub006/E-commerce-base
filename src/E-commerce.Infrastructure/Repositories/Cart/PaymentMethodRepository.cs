using E_commerce.Domain.Entities.Cart;
using E_commerce.Domain.Interfaces.Cart;
using E_commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace E_commerce.Infrastructure.Repositories.Cart;

public class PaymentMethodRepository : IPaymentMethod
{
    private readonly AppDbContext _context;
    public PaymentMethodRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<PaymentMethod>> GetPaymentMethodsAsync()
    {
        return await _context.PaymentMethods
                             .AsNoTracking()
                             .ToListAsync();
    }
}
