using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;
using System.Collections.Concurrent;

namespace JobBoard.Infrastructure.Repositories;

public class InMemoryEmployerVerificationRepository : IEmployerVerificationRepository
{
    private readonly ConcurrentDictionary<Guid, EmployerVerification> _store = new();

    public Task AddAsync(EmployerVerification ev, CancellationToken cancellationToken = default)
    {
        _store[ev.Id] = ev;
        return Task.CompletedTask;
    }

    public Task<EmployerVerification?> GetByEmployerIdAsync(Guid employerId, CancellationToken cancellationToken = default)
    {
        var ev = _store.Values.FirstOrDefault(x => x.EmployerProfileId == employerId);
        return Task.FromResult(ev);
    }
}
