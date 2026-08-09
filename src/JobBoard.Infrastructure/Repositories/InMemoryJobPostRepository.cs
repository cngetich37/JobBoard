using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;
using System.Collections.Concurrent;

namespace JobBoard.Infrastructure.Repositories;

public class InMemoryJobPostRepository : IJobPostRepository
{
    private readonly ConcurrentDictionary<Guid, JobPost> _store = new();

    public Task AddAsync(JobPost job, CancellationToken cancellationToken = default)
    {
        _store[job.Id] = job;
        return Task.CompletedTask;
    }

    public Task<JobPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(id, out var job);
        return Task.FromResult(job);
    }

    public Task UpdateAsync(JobPost job, CancellationToken cancellationToken = default)
    {
        _store[job.Id] = job;
        return Task.CompletedTask;
    }
}
