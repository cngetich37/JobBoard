namespace JobBoard.Client.Shared.Dtos.Jobs;

using JobBoard.Client.Shared.Enums;

public class JobPostSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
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
}
