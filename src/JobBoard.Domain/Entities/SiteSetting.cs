namespace JobBoard.Domain.Entities;

/// <summary>
/// Represents a site-wide setting or configuration value.
/// </summary>
public class SiteSetting
{
    /// <summary>
    /// The unique key for this setting.
    /// </summary>
    public string Key { get; set; } = default!;

    /// <summary>
    /// The value of this setting.
    /// </summary>
    public string Value { get; set; } = default!;

    /// <summary>
    /// An optional description of what this setting does.
    /// </summary>
    public string? Description { get; set; }
}
