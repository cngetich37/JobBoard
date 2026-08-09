using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;
using System.Collections.Concurrent;

namespace JobBoard.Infrastructure.Repositories;

public class InMemoryNotificationLogRepository : INotificationLogRepository
{
    private readonly ConcurrentDictionary<Guid, NotificationLog> _store = new();

    public Task AddAsync(NotificationLog log, CancellationToken cancellationToken = default)
    {
        _store[log.Id] = log;
        return Task.CompletedTask;
    }

    public Task<IEnumerable<NotificationLog>> GetPendingAsync(int max = 50, CancellationToken cancellationToken = default)
    {
        var items = _store.Values.Where(x => x.Status == JobBoard.Domain.Enums.NotificationStatus.Pending).Take(max);
        return Task.FromResult(items);
    }

    public Task UpdateAsync(NotificationLog log, CancellationToken cancellationToken = default)
    {
        _store[log.Id] = log;
        return Task.CompletedTask;
    }
}
