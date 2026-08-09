using JobBoard.Domain.Entities.Common;
using JobBoard.Domain.Enums;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Outbox-style notification log for durable, inspectable notifications.
/// </summary>
public class NotificationLog : BaseEntity
{
    public Guid? ToUserId { get; set; }
    public string ToEmail { get; set; } = default!;
    public string Subject { get; set; } = default!;
    public string Body { get; set; } = default!;
    public string Channel { get; set; } = "Email";
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    public int RetryCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? SentAt { get; set; }
    public string? LastError { get; set; }
}
