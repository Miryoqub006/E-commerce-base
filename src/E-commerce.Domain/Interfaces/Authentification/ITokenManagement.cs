using System.Security.Claims;

namespace E_commerce.Domain.Interfaces.Authentification;

public interface ITokenManagement
{
    public string GetRefreshToken();

    public List<Claim> GetUserClaimsByToken(string token);
    public Task<bool> ValidateRefreshTokenAsync(string refreshToken);
    public Task<string> GetUserIdByRefreshTokenAsync(string refreshToken);
    public Task<int> AddRefreshTokenAsync(string userId, string refreshToken);

    public Task<int> UpdateRefreshTokenAsync(string userId, string refreshToken);
    public string GenerateToken(List<Claim> claims);

}
