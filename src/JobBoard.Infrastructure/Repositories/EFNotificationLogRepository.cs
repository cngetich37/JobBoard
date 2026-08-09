using Microsoft.EntityFrameworkCore;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;
using JobBoard.Domain.Enums;

namespace JobBoard.Infrastructure.Repositories;

public class EFNotificationLogRepository : INotificationLogRepository
{
    private readonly JobBoard.Infrastructure.Persistence.ApplicationDbContext _db;

    public EFNotificationLogRepository(JobBoard.Infrastructure.Persistence.ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(NotificationLog log, CancellationToken cancellationToken = default)
    {
        await _db.NotificationLogs.AddAsync(log, cancellationToken);
    }

    public async Task<IEnumerable<NotificationLog>> GetPendingAsync(int max = 50, CancellationToken cancellationToken = default)
    {
        return await _db.NotificationLogs.Where(n => n.Status == NotificationStatus.Pending).OrderBy(n => n.CreatedAt).Take(max).ToListAsync(cancellationToken);
    }

    public Task UpdateAsync(NotificationLog log, CancellationToken cancellationToken = default)
    {
        _db.NotificationLogs.Update(log);
        return Task.CompletedTask;
    }
}
