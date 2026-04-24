using E_commerce.Application.DTOs.Identity;
using E_commerce.Domain.Entities.Auth;
using E_commerce.Domain.Interfaces.Authentification;
using E_commerce.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace E_commerce.Infrastructure.Repositories.Authentification;

public class UserManagement : IUserManagement
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IRoleManagement _roleManagement;
    private readonly AppDbContext _appDbContext;

    public UserManagement(UserManager<AppUser> userManager, IRoleManagement roleManagement, AppDbContext appDbContext)
    {
        _userManager = userManager;
        _roleManagement = roleManagement;
        _appDbContext = appDbContext;
    }

    public async Task<bool> CreateUserAsync(AppUser user)
    {
        var _user = await GetUserByEmailAsync(user.Email);
        if (_user != null)
        {
            return false;
        }
        var result = await _userManager.CreateAsync(user, user.PasswordHash);
        return result.Succeeded;
    }

    public async Task<IEnumerable<AppUser>> GetAllUsersAsync()
    {
        return await _userManager.Users.ToListAsync();
    }

    public async Task<AppUser> GetUserByEmailAsync(string email)
    {
        return await _userManager.FindByEmailAsync(email);
    }

    public async Task<AppUser> GetUserByIdAsync(string id)
    {
        return await _userManager.FindByIdAsync(id);
    }

    public async Task<List<Claim>> GetUserClaimsAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return new List<Claim>();

        var roleName = (await _userManager.GetRolesAsync(user)).FirstOrDefault();

        var claims = new List<Claim>()
        {
           new Claim("FullName", user.Fullname),
           new Claim(ClaimTypes.NameIdentifier, user.Id),
           new Claim(ClaimTypes.Email, user.Email!),
           new Claim(ClaimTypes.Role, roleName ?? "User")
        };

        return claims;
    }

    public async Task<bool> LoginUserAsync(string email,string password)
    {
        var _user = await GetUserByEmailAsync(email);
        if (_user == null)
        {
            return false;
        }
        var _roleName = await _roleManagement.GetUserRoleAsync(_user!.Email!);
        if(string.IsNullOrEmpty(_roleName))
        {
            return false;
        }
        return await _userManager.CheckPasswordAsync(_user, password);

    }

    public async Task<int> RemoveUserByEmailAsync(string email)
    {
        var _user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        _appDbContext.Users.Remove(_user!);
        return await _appDbContext.SaveChangesAsync();
    }
}
