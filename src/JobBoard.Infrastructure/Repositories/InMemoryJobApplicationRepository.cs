using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;
using System.Collections.Concurrent;

namespace JobBoard.Infrastructure.Repositories;

public class InMemoryJobApplicationRepository : IJobApplicationRepository
{
    private readonly ConcurrentDictionary<Guid, JobApplication> _store = new();

    public Task<IEnumerable<JobApplication>> GetStaleUnderReviewAsync(TimeSpan olderThan, CancellationToken cancellationToken = default)
    {
        var cutoff = DateTimeOffset.UtcNow.Subtract(olderThan);
        var items = _store.Values.Where(a => a.Status == JobBoard.Domain.Enums.ApplicationStatus.UnderReview && a.AppliedAt <= cutoff);
        return Task.FromResult((IEnumerable<JobApplication>)items.ToList());
    }
}
