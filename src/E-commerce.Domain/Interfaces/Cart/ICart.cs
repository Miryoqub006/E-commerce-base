using E_commerce.Domain.Entities.Cart;

namespace E_commerce.Domain.Interfaces.Cart;

public interface ICart
{
    public Task<int> SaveCheckOutAsync(IEnumerable<Archive> archives);
}
