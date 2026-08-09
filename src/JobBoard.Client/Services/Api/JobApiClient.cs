using JobBoard.Client.Shared.Dtos.Jobs;
using JobBoard.Client.Shared.Dtos.Common;
using System.Net.Http.Json;

namespace JobBoard.Client.Services.Api;

public class JobApiClient : IJobApiClient
{
    private readonly HttpClient _httpClient;

    public JobApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PaginatedList<JobPostSummaryDto>?> SearchJobsAsync(
        string? keyword = null,
        Guid? categoryId = null,
        string? city = null,
        bool? isRemote = null,
        string? employmentType = null,
        decimal? salaryMin = null,
        decimal? salaryMax = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrEmpty(keyword))
            queryParams.Add($"keyword={Uri.EscapeDataString(keyword)}");
        if (categoryId.HasValue)
            queryParams.Add($"categoryId={categoryId}");
        if (!string.IsNullOrEmpty(city))
            queryParams.Add($"city={Uri.EscapeDataString(city)}");
        if (isRemote.HasValue)
            queryParams.Add($"isRemote={isRemote}");
        if (!string.IsNullOrEmpty(employmentType))
            queryParams.Add($"employmentType={employmentType}");
        if (salaryMin.HasValue)
            queryParams.Add($"salaryMin={salaryMin}");
        if (salaryMax.HasValue)
            queryParams.Add($"salaryMax={salaryMax}");
        queryParams.Add($"pageNumber={pageNumber}");
        queryParams.Add($"pageSize={pageSize}");

        var queryString = string.Join("&", queryParams);
        var url = $"/api/jobs?{queryString}";

        try
        {
            return await _httpClient.GetFromJsonAsync<PaginatedList<JobPostSummaryDto>>(url, cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<JobPostDetailDto?> GetJobByIdAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<JobPostDetailDto>($"/api/jobs/{jobId}", cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<Guid?> CreateJobPostAsync(CreateJobPostRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/jobs", request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsJsonAsync<Guid>(cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> UpdateJobPostAsync(Guid jobId, UpdateJobPostRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/jobs/{jobId}", request, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> PublishJobPostAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync($"/api/jobs/{jobId}/publish", null, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> CloseJobPostAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync($"/api/jobs/{jobId}/close", null, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteJobPostAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/jobs/{jobId}", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<PaginatedList<JobBoard.Client.Shared.Dtos.Applications.ApplicantSummaryDto>?> GetApplicantsForJobAsync(
        Guid jobId,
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
        var url = $"/api/jobs/{jobId}/applicants?{queryString}";

        try
        {
            return await _httpClient.GetFromJsonAsync<PaginatedList<JobBoard.Client.Shared.Dtos.Applications.ApplicantSummaryDto>>(url, cancellationToken);
        }
        catch
        {
            return null;
        }
    }
}
