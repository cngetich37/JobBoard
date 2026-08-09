namespace JobBoard.Client.Shared.Dtos.Auth;

public class RefreshRequest
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
