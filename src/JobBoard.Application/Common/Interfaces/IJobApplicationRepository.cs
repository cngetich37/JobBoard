using JobBoard.Domain.Entities;

namespace JobBoard.Application.Common.Interfaces;

public interface IJobApplicationRepository
{
    Task<IEnumerable<JobApplication>> GetStaleUnderReviewAsync(TimeSpan olderThan, CancellationToken cancellationToken = default);
}
