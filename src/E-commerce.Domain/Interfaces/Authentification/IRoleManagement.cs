using E_commerce.Domain.Entities.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Domain.Interfaces.Authentification;

public interface IRoleManagement
{
    public Task<string>? GetUserRoleAsync(string email);
    public Task<bool> SetUserToRoleAsync(AppUser appUser, string roleName);
}
