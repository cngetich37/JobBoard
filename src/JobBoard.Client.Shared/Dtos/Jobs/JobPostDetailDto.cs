namespace JobBoard.Client.Shared.Dtos.Jobs;

using JobBoard.Client.Shared.Enums;

public class JobPostDetailDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Responsibilities { get; set; }
    public string? Requirements { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyDescription { get; set; }
    public string? CompanyWebsite { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public bool IsRemote { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string SalaryCurrency { get; set; } = "USD";
    public JobStatus Status { get; set; }
    public DateTimeOffset? PostedAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public int ApplicantCount { get; set; }
}
