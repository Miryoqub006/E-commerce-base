using AutoMapper;
using E_commerce.Application.DTOs.Cart;
using E_commerce.Application.Services.Interfaces.Cart;
using E_commerce.Domain.Interfaces.Cart;

namespace E_commerce.Application.Services.Implementations;

public class PaymentMethodService : IPaymentMethodService
{
    private readonly IPaymentMethod _paymentMethod;
    private readonly IMapper _mapper;

    public PaymentMethodService(IPaymentMethod paymentMethod, IMapper mapper)
    {
        _paymentMethod = paymentMethod;
        _mapper = mapper;   
    }

    public async Task<IEnumerable<GetPaymentMethod>> GetPaymentMethodsAsync()
    {
        var paymentMethods = await _paymentMethod.GetPaymentMethodsAsync();
        if(!paymentMethods.Any())
        {
            throw new Exception("No payment methods found.");
        }

        return _mapper.Map<IEnumerable<GetPaymentMethod>>(paymentMethods);
    }
}
