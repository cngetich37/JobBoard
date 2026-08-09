using System.Net.Http.Json;
using JobBoard.Client.Models;

namespace JobBoard.Client.Services;

public class JobService : IJobService
{
    private readonly HttpClient _http;

    public JobService(HttpClient http)
    {
        _http = http;
    }

    public async Task<IEnumerable<JobDto>> GetJobsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var res = await _http.GetFromJsonAsync<IEnumerable<JobDto>>("/api/jobs", cancellationToken);
            if (res != null) return res;
        }
        catch { }

        // fallback demo data
        return new[]
        {
            new JobDto { Id = Guid.NewGuid(), Title = "Senior Backend Engineer", Company = "Contoso Ltd", LocationCity = "Remote", SalaryMin = 110000, SalaryMax = 140000, Status = JobBoard.Client.Shared.Enums.JobStatus.Published, PostedAt = DateTimeOffset.UtcNow.AddDays(-3) },
            new JobDto { Id = Guid.NewGuid(), Title = "Frontend Engineer", Company = "Fabrikam", LocationCity = "Nairobi", SalaryMin = 60000, SalaryMax = 80000, Status = JobBoard.Client.Shared.Enums.JobStatus.Published, PostedAt = DateTimeOffset.UtcNow.AddDays(-10) }
        };
    }

    public async Task<JobDto?> GetJobAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var res = await _http.GetFromJsonAsync<JobDto>($"/api/jobs/{id}", cancellationToken);
            if (res != null) return res;
        }
        catch { }

        // no demo lookup by id for simplicity
        return null;
    }
}
