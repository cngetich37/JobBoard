using JobBoard.Client.Shared.Dtos.Profiles;
using System.Net.Http.Json;

namespace JobBoard.Client.Services.Api;

public class ProfileApiClient : IProfileApiClient
{
    private readonly HttpClient _httpClient;

    public ProfileApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<JobSeekerProfileDto?> GetJobSeekerProfileAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<JobSeekerProfileDto>("/api/profiles/jobseeker/me", cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> UpdateJobSeekerProfileAsync(UpdateJobSeekerProfileRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync("/api/profiles/jobseeker/me", request, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<ResumeDto?> UploadResumeAsync(MultipartFormDataContent content, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync("/api/profiles/jobseeker/me/resumes", content, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsJsonAsync<ResumeDto>(cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> DeleteResumeAsync(Guid resumeId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/profiles/jobseeker/me/resumes/{resumeId}", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<EmployerProfileDto?> GetEmployerProfileAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<EmployerProfileDto>("/api/profiles/employer/me", cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> UpdateEmployerProfileAsync(UpdateEmployerProfileRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync("/api/profiles/employer/me", request, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
