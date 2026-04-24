using E_commerce.Domain.Entities.Cart;

namespace E_commerce.Domain.Interfaces.Cart;

public interface IPaymentMethod
{
    public Task<IEnumerable<PaymentMethod>> GetPaymentMethodsAsync();
}
