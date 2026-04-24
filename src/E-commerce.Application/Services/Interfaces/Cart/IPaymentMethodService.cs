using E_commerce.Application.DTOs.Cart;

namespace E_commerce.Application.Services.Interfaces.Cart;

public interface IPaymentMethodService
{
    public Task<IEnumerable<GetPaymentMethod>> GetPaymentMethodsAsync();
}
