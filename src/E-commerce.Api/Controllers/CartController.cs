using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Cart;
using E_commerce.Application.Services.Interfaces.Cart;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }
    [HttpPost("checkout")]
    public async Task<IActionResult> CheckOut([FromBody] Checkout checkout)
    {
        if(!ModelState .IsValid)
            return BadRequest(ModelState);

        var result = await _cartService.CheckOutAsync(checkout);
        if(result.Success)
            return Ok(result);

        return BadRequest(result);
    }
    [HttpPost("save-checkout")]
    public async Task<IActionResult> SaveCheckOutHistory([FromBody] IEnumerable<CreateArchive> archives)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await _cartService.SaveCheckOutHistoryAsync(archives);
        if(result > 0)
            return Ok(new ServiceResponse
            {
                Success = true,
                Message = "Checkout history saved successfully."
            });
        return BadRequest(new ServiceResponse
        {
            Success = false,
            Message = "Failed to save checkout history."
        });
    }

}
