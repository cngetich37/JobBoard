using JobBoard.Client.Shared.Dtos.Admin;
using JobBoard.Client.Shared.Dtos.Common;
using System.Net.Http.Json;

namespace JobBoard.Client.Services.Api;

public class AdminApiClient : IAdminApiClient
{
    private readonly HttpClient _httpClient;

    public AdminApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PaginatedList<AdminUserDto>?> GetUsersAsync(
        string? role = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrEmpty(role))
            queryParams.Add($"role={Uri.EscapeDataString(role)}");
        if (isActive.HasValue)
            queryParams.Add($"isActive={isActive}");
        queryParams.Add($"pageNumber={pageNumber}");
        queryParams.Add($"pageSize={pageSize}");

        var queryString = string.Join("&", queryParams);
        var url = $"/api/admin/users?{queryString}";

        try
        {
            return await _httpClient.GetFromJsonAsync<PaginatedList<AdminUserDto>>(url, cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> DeactivateUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync($"/api/admin/users/{userId}/deactivate", null, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ReactivateUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync($"/api/admin/users/{userId}/reactivate", null, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<SiteSettingDto>?> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<SiteSettingDto>>("/api/admin/settings", cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> UpdateSettingAsync(string key, UpdateSiteSettingRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/admin/settings/{key}", request, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
