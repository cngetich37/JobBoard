using System.Security.Claims;
using System.Text.Json;
using Blazored.LocalStorage;

namespace JobBoard.Client.Services.Auth;

public class TokenService : ITokenService
{
    private const string AccessTokenKey = "accessToken";
    private const string RefreshTokenKey = "refreshToken";
    private readonly ILocalStorageService _localStorage;

    public TokenService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task SetAccessTokenAsync(string token)
    {
        await _localStorage.SetItemAsStringAsync(AccessTokenKey, token);
    }

    public async Task SetRefreshTokenAsync(string token)
    {
        await _localStorage.SetItemAsStringAsync(RefreshTokenKey, token);
    }

    public async Task<string?> GetAccessTokenAsync()
    {
        try
        {
            return await _localStorage.GetItemAsStringAsync(AccessTokenKey);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<string?> GetRefreshTokenAsync()
    {
        try
        {
            return await _localStorage.GetItemAsStringAsync(RefreshTokenKey);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task ClearTokensAsync()
    {
        try
        {
            await _localStorage.RemoveItemAsync(AccessTokenKey);
            await _localStorage.RemoveItemAsync(RefreshTokenKey);
        }
        catch (Exception)
        {
            // Ignore errors during cleanup
        }
    }

    public List<Claim> ParseClaimsFromJwt(string jwt)
    {
        var claims = new List<Claim>();
        var payload = jwt.Split('.')[1];

        // Add padding if necessary
        var jsonPayload = payload.Replace('-', '+').Replace('_', '/');
        var padding = 4 - (jsonPayload.Length % 4);
        if (padding != 4)
        {
            jsonPayload += new string('=', padding);
        }

        var jsonBytes = Convert.FromBase64String(jsonPayload);
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

        if (keyValuePairs != null)
        {
            foreach (var kvp in keyValuePairs)
            {
                var claimType = kvp.Key;
                var claimValue = kvp.Value switch
                {
                    JsonElement element => element.GetString(),
                    _ => kvp.Value?.ToString()
                };

                if (claimValue != null)
                {
                    claims.Add(new Claim(claimType, claimValue));
                }
            }
        }

        return claims;
    }

    public bool IsTokenExpired(string? token)
    {
        var expiration = GetTokenExpiration(token);
        return expiration == null || expiration <= DateTime.UtcNow;
    }

    public DateTime? GetTokenExpiration(string? token)
    {
        if (string.IsNullOrEmpty(token))
            return null;

        try
        {
            var claims = ParseClaimsFromJwt(token);
            var expClaim = claims.FirstOrDefault(c => c.Type == "exp");

            if (expClaim == null || !long.TryParse(expClaim.Value, out var unixTime))
                return null;

            var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(unixTime);
            return dateTime;
        }
        catch
        {
            return null;
        }
    }
}
