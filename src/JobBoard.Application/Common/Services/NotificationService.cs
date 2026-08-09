using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;

namespace JobBoard.Application.Common.Services;

public interface INotificationService
{
    Task EnqueueEmailAsync(string toEmail, string subject, string body, Guid? toUserId = null, CancellationToken cancellationToken = default);
}

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _uow;

    public NotificationService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task EnqueueEmailAsync(string toEmail, string subject, string body, Guid? toUserId = null, CancellationToken cancellationToken = default)
    {
        var note = new NotificationLog
        {
            ToUserId = toUserId,
            ToEmail = toEmail,
            Subject = subject,
            Body = body,
            Channel = "Email",
            Status = JobBoard.Domain.Enums.NotificationStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _uow.NotificationLogs.AddAsync(note, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
