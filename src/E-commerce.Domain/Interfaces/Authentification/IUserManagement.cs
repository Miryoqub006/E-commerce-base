using E_commerce.Domain.Entities.Auth;
using System.Security.Claims;


namespace E_commerce.Domain.Interfaces.Authentification;

public interface IUserManagement
{
    public Task<bool> CreateUserAsync(AppUser user);
    public Task<bool> LoginUserAsync(string email,string password);
    public Task<AppUser> GetUserByEmailAsync(string email);

    public Task<AppUser> GetUserByIdAsync(string id);

    public Task<IEnumerable<AppUser>> GetAllUsersAsync();

    public Task<int> RemoveUserByEmailAsync(string email);

    public Task<List<Claim>> GetUserClaimsAsync(string email);



}
