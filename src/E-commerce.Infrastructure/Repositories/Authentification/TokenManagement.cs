using E_commerce.Domain.Entities.Auth;
using E_commerce.Domain.Interfaces.Authentification;
using E_commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace E_commerce.Infrastructure.Repositories.Authentification;

public class TokenManagement : ITokenManagement
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;

    public TokenManagement(IConfiguration configuration, AppDbContext context)
    {
        _configuration = configuration;
        _context = context;
    }
    public async Task<int> AddRefreshTokenAsync(string userId, string refreshToken)
    {
        _context.RefreshTokens.Add(new RefreshToken
        {
            UserId = userId,
            Token = refreshToken
        });

        return await _context.SaveChangesAsync();
    }

    public string GenerateToken(List<Claim> claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiration = DateTime.UtcNow.AddHours(2);
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public  string GetRefreshToken()
    {
        byte byteSize = 64;
        byte[] bytes = new byte[byteSize];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(bytes);
        }
        return Convert.ToBase64String(bytes);
    }

    public List<Claim> GetUserClaimsByToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        if(jwtToken != null)
        {
            return jwtToken.Claims.ToList();
        }
        return new List<Claim>();
    }

    public async Task<string> GetUserIdByRefreshTokenAsync(string refreshToken)
    {
        var token = await _context.RefreshTokens.FindAsync(refreshToken);
        return token!.UserId;
    }

    public async Task<int> UpdateRefreshTokenAsync(string userId, string refreshToken)
    {
        var token = await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        if (token == null)
        {
            return 0;
        }
        token.Token = refreshToken;


        return await _context.SaveChangesAsync();

    }

    public async Task<bool> ValidateRefreshTokenAsync(string refreshToken)
    {
        var token = await _context.RefreshTokens.FindAsync(refreshToken);
        if(token == null)
        {
            return false;
        }
        return true;
    }
}
