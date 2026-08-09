using System.Net.Http.Json;

namespace JobBoard.Client.Services.Api;

public static class HttpContentExtensions
{
    public static async Task<T?> ReadAsJsonAsync<T>(this HttpContent content, CancellationToken cancellationToken = default)
    {
        using var stream = await content.ReadAsStreamAsync(cancellationToken);
        return await System.Text.Json.JsonSerializer.DeserializeAsync<T>(stream, cancellationToken: cancellationToken);
    }
}
