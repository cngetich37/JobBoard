namespace JobBoard.Domain.Entities.Common;

/// <summary>
/// Base class for auditable entities that track creation and modification.
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    /// <summary>
    /// Date and time when the entity was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// User ID or name that created the entity.
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Date and time when the entity was last modified.
    /// </summary>
    public DateTimeOffset? LastModifiedAt { get; set; }

    /// <summary>
    /// User ID or name that last modified the entity.
    /// </summary>
    public string? LastModifiedBy { get; set; }
}
