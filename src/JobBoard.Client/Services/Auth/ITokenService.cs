using System.Security.Claims;

namespace JobBoard.Client.Services.Auth;

public interface ITokenService
{
    Task SetAccessTokenAsync(string token);
    Task SetRefreshTokenAsync(string token);
    Task<string?> GetAccessTokenAsync();
    Task<string?> GetRefreshTokenAsync();
    Task ClearTokensAsync();
    List<Claim> ParseClaimsFromJwt(string jwt);
    bool IsTokenExpired(string? token);
    DateTime? GetTokenExpiration(string? token);
}
