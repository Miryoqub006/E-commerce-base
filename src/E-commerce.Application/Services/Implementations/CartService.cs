using AutoMapper;
using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Cart;
using E_commerce.Application.Services.Interfaces.Cart;
using E_commerce.Domain.Entities;
using E_commerce.Domain.Entities.Cart;
using E_commerce.Domain.Interfaces.Cart;
using E_commerce.Domain.Interfaces.IGenericRepositories;

namespace E_commerce.Application.Services.Implementations;

public class CartService : ICartService
{
    private readonly ICart _cart;
    private readonly  IPaymentMethodService _paymentMethodService;
    private readonly IMapper _mapper;
    private readonly IPaymentSerivce _paymentSerivce;
    private readonly IGenericRepository<Product> _products;

    public CartService(ICart cart,
                       IPaymentMethodService paymentMethodService,
                       IMapper mapper, 
                       IPaymentSerivce paymentSerivce,
                       IGenericRepository<Product> products)
    {
        _cart = cart;
        _paymentMethodService = paymentMethodService;
        _mapper = mapper;
        _paymentSerivce = paymentSerivce;
        _products = products;
    }


    public async Task<ServiceResponse> CheckOutAsync(Checkout checkout)
    {
        var (products, totalAmount) = await GetTotalAmount(checkout.Carts);
        var paymentMethod = await _paymentMethodService.GetPaymentMethodsAsync();

        if (paymentMethod.Any(pm => pm.Id == checkout.PaymentMethodId))
        {
            return await _paymentSerivce.Pay(totalAmount,products,checkout.Carts);
        }
        return new ServiceResponse
        {
            Success = false,
            Message = "Invalid payment method."
        };


    }

    public async Task<int> SaveCheckOutHistoryAsync(IEnumerable<CreateArchive> archives)
    {
        var mappedArchives = _mapper.Map<IEnumerable<Archive>>(archives);
        return await _cart.SaveCheckOutAsync(mappedArchives);

    }

    private async Task<(IEnumerable<Product>, decimal)> GetTotalAmount(IEnumerable<ProcessCart> processCarts )
    {
        if(processCarts == null || !processCarts.Any())
            return (Enumerable.Empty<Product>(), 0);
         
        var products = await _products.GetAllAsync();
        if(products == null || !products.Any())
            return (Enumerable.Empty<Product>(), 0);

        var cartProducts = processCarts
            .Select(cartItem => products.FirstOrDefault(p => p.Id == cartItem.ProductId))
            .Where(p => p != null)
            .ToList();
        
        var totalAmount = processCarts
            .Where(cartItem => cartProducts.Any(p => p!.Id == cartItem.ProductId))
            .Sum(cartItem => cartProducts.First(p => p!.Id == cartItem.ProductId)!.Price * cartItem.Quantity);

        return (cartProducts!, totalAmount);
    }
}
