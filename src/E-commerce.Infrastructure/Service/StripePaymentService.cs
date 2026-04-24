using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Cart;
using E_commerce.Application.Services.Interfaces.Cart;
using E_commerce.Domain.Entities;
using Stripe.Checkout;

namespace E_commerce.Infrastructure.Service;

public class StripePaymentService : IPaymentSerivce
{
    public async Task<ServiceResponse> Pay(decimal amount, IEnumerable<Product> products, IEnumerable<ProcessCart> processCarts)
    {
        try
        {
            var lineItems = new List<SessionLineItemOptions>();
            foreach (var item in products)
            {
                int quantity = processCarts.FirstOrDefault(p => p.ProductId == item.Id)?.Quantity ?? 0;
                lineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Name,
                            Description = item.Description
                        },
                        UnitAmount = (long)(item.Price * 100)
                    },
                    Quantity = quantity
                });
            }
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = lineItems,
                Mode = "payment",
                SuccessUrl = "https://localhost:5001/success",
                CancelUrl = "https://localhost:5001/cancel"
            };
            var service = new SessionService();
            Session session = await service.CreateAsync(options);
            return new ServiceResponse { Success = true, Message = session.Url };
        }
        catch (Exception ex)
        {
            return new ServiceResponse { Success = false, Message = ex.Message };
        }
    }
}
