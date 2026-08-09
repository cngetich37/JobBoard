using JobBoard.Domain.Entities.Common;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Records automated or user-reported flags against a JobPost for moderation/audit.
/// </summary>
public class JobPostFlag : BaseEntity
{
    public Guid JobPostId { get; set; }
    public JobPost JobPost { get; set; } = default!;

    /// <summary>
    /// Flag type, e.g. SuspiciousSalary, PaymentRequestLanguage, NewAccountHighValue, NoWebPresence, UserReported
    /// </summary>
    public string FlagType { get; set; } = default!;

    public string? Details { get; set; }
    public Guid? ReportedByUserId { get; set; }
    public DateTimeOffset ReportedAt { get; set; }

    public bool Resolved { get; set; }
    public Guid? ResolvedByUserId { get; set; }
    public DateTimeOffset? ResolvedAt { get; set; }
}
