using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Identity;

namespace E_commerce.Application.Services.Interfaces.Authentification;

public interface IAuthentificationService
{
        public Task<LoginResponse> LoginAsync(LoginUser loginUser);
        public Task<ServiceResponse> RegisterAsync(CreateUser createUser);
        public Task<LoginResponse> ReviveTokenAsync(string refreshToken);
}
