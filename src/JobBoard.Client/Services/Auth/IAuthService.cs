using System.Security.Claims;

namespace JobBoard.Client.Services.Auth;

public interface IAuthService
{
    Task<bool> LoginAsync(string email, string password);
    Task<bool> RegisterAsync(string email, string password, string firstName, string lastName, string role);
    Task LogoutAsync();
    Task<bool> RefreshTokenAsync();
    Task<Guid?> GetCurrentUserIdAsync();
    Task<string?> GetCurrentUserRoleAsync();
    Task<bool> IsAuthenticatedAsync();
}
