using System.Security.Claims;
using System.Net.Http.Json;
using JobBoard.Client.Shared.Dtos.Auth;
using Microsoft.AspNetCore.Components.Authorization;

namespace JobBoard.Client.Services.Auth;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ITokenService _tokenService;
    private readonly CustomAuthenticationStateProvider _authStateProvider;

    public AuthService(HttpClient httpClient, ITokenService tokenService, AuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _tokenService = tokenService;
        _authStateProvider = (CustomAuthenticationStateProvider)authStateProvider;
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        try
        {
            var request = new LoginRequest { Email = email, Password = password };
            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", request);

                        if (!response.IsSuccessStatusCode)
                            return false;

                        var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (authResponse == null)
                return false;

            await _tokenService.SetAccessTokenAsync(authResponse.AccessToken);
            await _tokenService.SetRefreshTokenAsync(authResponse.RefreshToken);
            await _authStateProvider.MarkUserAsAuthenticated(authResponse.AccessToken);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> RegisterAsync(string email, string password, string firstName, string lastName, string role)
    {
        try
        {
            var request = new RegisterRequest 
            { 
                Email = email, 
                Password = password, 
                FirstName = firstName, 
                LastName = lastName,
                Role = Enum.Parse<JobBoard.Client.Shared.Enums.UserRole>(role)
            };
            var response = await _httpClient.PostAsJsonAsync("/api/auth/register", request);

                        if (!response.IsSuccessStatusCode)
                            return false;

                        var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (authResponse == null)
                return false;

            await _tokenService.SetAccessTokenAsync(authResponse.AccessToken);
            await _tokenService.SetRefreshTokenAsync(authResponse.RefreshToken);
            await _authStateProvider.MarkUserAsAuthenticated(authResponse.AccessToken);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            var refreshToken = await _tokenService.GetRefreshTokenAsync();
            if (!string.IsNullOrEmpty(refreshToken))
            {
                var request = new RefreshRequest 
                { 
                    AccessToken = await _tokenService.GetAccessTokenAsync() ?? string.Empty,
                    RefreshToken = refreshToken 
                };
                await _httpClient.PostAsJsonAsync("/api/auth/logout", request);
            }
        }
        catch (Exception)
        {
            // Continue with logout even if the API call fails
        }
        finally
        {
            await _authStateProvider.MarkUserAsLoggedOut();
        }
    }

    public async Task<bool> RefreshTokenAsync()
    {
        try
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var refreshToken = await _tokenService.GetRefreshTokenAsync();

            if (string.IsNullOrEmpty(refreshToken))
                return false;

            var request = new RefreshRequest 
            { 
                AccessToken = accessToken ?? string.Empty,
                RefreshToken = refreshToken 
            };

            var response = await _httpClient.PostAsJsonAsync("/api/auth/refresh", request);

            if (!response.IsSuccessStatusCode)
            {
                await _authStateProvider.MarkUserAsLoggedOut();
                return false;
            }

            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (authResponse == null)
                return false;

            await _tokenService.SetAccessTokenAsync(authResponse.AccessToken);
            await _tokenService.SetRefreshTokenAsync(authResponse.RefreshToken);
            await _authStateProvider.MarkUserAsAuthenticated(authResponse.AccessToken);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<Guid?> GetCurrentUserIdAsync()
    {
        var token = await _tokenService.GetAccessTokenAsync();
        if (string.IsNullOrEmpty(token))
            return null;

        var claims = _tokenService.ParseClaimsFromJwt(token);
        var subClaim = claims.FirstOrDefault(c => c.Type == "sub");

        return subClaim != null && Guid.TryParse(subClaim.Value, out var userId) ? userId : null;
    }

    public async Task<string?> GetCurrentUserRoleAsync()
    {
        var token = await _tokenService.GetAccessTokenAsync();
        if (string.IsNullOrEmpty(token))
            return null;

        var claims = _tokenService.ParseClaimsFromJwt(token);
        var roleClaim = claims.FirstOrDefault(c => c.Type == "role" || c.Type == ClaimTypes.Role);

        return roleClaim?.Value;
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await _tokenService.GetAccessTokenAsync();
        return !string.IsNullOrEmpty(token) && !_tokenService.IsTokenExpired(token);
    }
}
