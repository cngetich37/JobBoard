namespace JobBoard.Client.Services.Auth;

public class CustomAuthorizationMessageHandler : DelegatingHandler
{
    private readonly ITokenService _tokenService;
    private readonly IAuthService _authService;

    public CustomAuthorizationMessageHandler(ITokenService tokenService, IAuthService authService)
    {
        _tokenService = tokenService;
        _authService = authService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _tokenService.GetAccessTokenAsync();

        if (!string.IsNullOrEmpty(token))
        {
            // Check if token is expired
            if (_tokenService.IsTokenExpired(token))
            {
                // Try to refresh
                var refreshed = await _authService.RefreshTokenAsync();
                if (refreshed)
                {
                    token = await _tokenService.GetAccessTokenAsync();
                }
            }

            if (!string.IsNullOrEmpty(token) && !_tokenService.IsTokenExpired(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
