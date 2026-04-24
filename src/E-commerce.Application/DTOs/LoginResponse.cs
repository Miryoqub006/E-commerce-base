namespace E_commerce.Application.DTOs;

public record LoginResponse(
    bool success = false, 
    string message = "",
    string token = "",
    string refreshToken = ""
    );