using E_commerce.Application.DTOs.Cart;
using E_commerce.Application.Services.Interfaces.Cart;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentMethodController : ControllerBase
{
    private readonly IPaymentMethodService _paymentMethodService;

    public PaymentMethodController(IPaymentMethodService paymentMethodService)
    {
        _paymentMethodService = paymentMethodService;
    }
    [HttpGet("payment-methods")]
    public async Task<ActionResult<IEnumerable<GetPaymentMethod>>> GetPaymentMethodsAsync()
    {
        try
        {
            var paymentMethods = await _paymentMethodService.GetPaymentMethodsAsync();
            return Ok(paymentMethods);
        }
        catch (Exception ex)
        {
            return NotFound(new { Message = ex.Message });
        }
    }
}
