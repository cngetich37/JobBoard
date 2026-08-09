using JobBoard.Client.Models;

namespace JobBoard.Client.Services;

public interface IJobService
{
    Task<IEnumerable<JobDto>> GetJobsAsync(CancellationToken cancellationToken = default);
    Task<JobDto?> GetJobAsync(Guid id, CancellationToken cancellationToken = default);
}
