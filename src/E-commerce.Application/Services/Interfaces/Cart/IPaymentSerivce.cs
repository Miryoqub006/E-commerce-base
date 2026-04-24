using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Cart;
using E_commerce.Domain.Entities;

namespace E_commerce.Application.Services.Interfaces.Cart;

public interface IPaymentSerivce
{
    public Task<ServiceResponse> Pay(decimal amount, IEnumerable<Product> products, IEnumerable<ProcessCart> processCarts);
}
