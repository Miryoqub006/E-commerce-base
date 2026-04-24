using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Cart;

namespace E_commerce.Application.Services.Interfaces.Cart;

public interface ICartService
{
    public Task<int> SaveCheckOutHistoryAsync(IEnumerable<CreateArchive> archives);
    public Task<ServiceResponse> CheckOutAsync(Checkout checkout); 
}
