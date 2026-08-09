using JobBoard.Client.Shared.Dtos.Applications;
using JobBoard.Client.Shared.Dtos.Common;
using System.Net.Http.Json;

namespace JobBoard.Client.Services.Api;

public class ApplicationApiClient : IApplicationApiClient
{
    private readonly HttpClient _httpClient;

    public ApplicationApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Guid?> ApplyToJobAsync(ApplyToJobRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/applications", request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsJsonAsync<Guid>(cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<PaginatedList<MyApplicationDto>?> GetMyApplicationsAsync(
        string? status = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrEmpty(status))
            queryParams.Add($"status={Uri.EscapeDataString(status)}");
        queryParams.Add($"pageNumber={pageNumber}");
        queryParams.Add($"pageSize={pageSize}");

        var queryString = string.Join("&", queryParams);
        var url = $"/api/applications/mine?{queryString}";

        try
        {
            return await _httpClient.GetFromJsonAsync<PaginatedList<MyApplicationDto>>(url, cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> WithdrawApplicationAsync(Guid applicationId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync($"/api/applications/{applicationId}/withdraw", null, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateApplicationStatusAsync(Guid applicationId, UpdateApplicationStatusRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/applications/{applicationId}/status", request, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
