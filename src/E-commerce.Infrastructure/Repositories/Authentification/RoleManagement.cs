using E_commerce.Domain.Entities.Auth;
using E_commerce.Domain.Interfaces.Authentification;
using Microsoft.AspNetCore.Identity;

namespace E_commerce.Infrastructure.Repositories.Authentification;

public class RoleManagement : IRoleManagement
{
    private readonly UserManager<AppUser> _userManager;

    public RoleManagement(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<string>? GetUserRoleAsync(string email)
    {
       var role = await _userManager.FindByEmailAsync(email);
       if(role == null) return null;

       var userRole = await _userManager.GetRolesAsync(role);
       return userRole.FirstOrDefault();
    }

    public async Task<bool> SetUserToRoleAsync(AppUser appUser, string roleName)
    {
        var result = await _userManager.AddToRoleAsync(appUser, roleName);
        return result.Succeeded;
    }
}
