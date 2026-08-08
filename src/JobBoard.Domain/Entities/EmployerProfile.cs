using JobBoard.Domain.Entities.Common;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Represents an employer's profile/company information.
/// </summary>
public class EmployerProfile : AuditableEntity
{
    /// <summary>
    /// The ID of the associated application user.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// The name of the company.
    /// </summary>
    public string CompanyName { get; set; } = default!;

    /// <summary>
    /// A detailed description of the company.
    /// </summary>
    public string? CompanyDescription { get; set; }

    /// <summary>
    /// The URL to the company's logo.
    /// </summary>
    public string? LogoUrl { get; set; }

    /// <summary>
    /// The company's website URL.
    /// </summary>
    public string? WebsiteUrl { get; set; }

    /// <summary>
    /// The industry the company operates in.
    /// </summary>
    public string? Industry { get; set; }

    /// <summary>
    /// The collection of job postings created by this employer.
    /// </summary>
    public ICollection<JobPost> JobPosts { get; set; } = [];
}
