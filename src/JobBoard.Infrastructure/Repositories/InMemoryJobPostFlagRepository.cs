using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;
using System.Collections.Concurrent;

namespace JobBoard.Infrastructure.Repositories;

public class InMemoryJobPostFlagRepository : IJobPostFlagRepository
{
    private readonly ConcurrentDictionary<Guid, JobPostFlag> _store = new();

    public Task AddAsync(JobPostFlag flag, CancellationToken cancellationToken = default)
    {
        _store[flag.Id] = flag;
        return Task.CompletedTask;
    }
}
