using JobBoard.Domain.Entities.Common;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Tracks employer verification and trust tier.
/// </summary>
public class EmployerVerification : AuditableEntity
{
    public Guid EmployerProfileId { get; set; }
    public EmployerProfile EmployerProfile { get; set; } = default!;

    /// <summary>
    /// Trust tier: Unverified, DomainVerified, ManuallyVerified
    /// Represented as a string to avoid tight coupling to UI enums.
    /// </summary>
    public string Tier { get; set; } = "Unverified";

    public DateTimeOffset VerifiedAt { get; set; }
    public Guid? VerifiedByUserId { get; set; }
}
