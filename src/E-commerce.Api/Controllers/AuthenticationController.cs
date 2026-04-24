using E_commerce.Application.DTOs.Identity;
using E_commerce.Application.Services.Interfaces.Authentification;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthentificationService _authenticationService;

    public AuthenticationController(IAuthentificationService authentificationService)
    {
        _authenticationService = authentificationService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CreateUser createUser)
    {
        var result = await _authenticationService.RegisterAsync(createUser);
        if (!result.Success)
        {
            return BadRequest(result.Message);
        }
        return Ok(result.Message);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUser loginUser)
    {
        var result = await _authenticationService.LoginAsync(loginUser);
        if (!result.success)
        {
            return BadRequest(result.message);
        }
        return Ok(result);
    }
    [HttpGet("refreshtoken")]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
        {
            return BadRequest("Refresh token is missing.");
        }
        var result = await _authenticationService.ReviveTokenAsync(refreshToken);
        if (!result.success)
        {
            return BadRequest(result.message);
        }
        return Ok(result);
    }
}