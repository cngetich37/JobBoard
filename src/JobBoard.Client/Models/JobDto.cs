using JobBoard.Client.Shared.Enums;

namespace JobBoard.Client.Models;

public class JobDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string SalaryCurrency { get; set; } = "USD";
    public JobStatus Status { get; set; } = JobStatus.Draft;
    public DateTimeOffset? PostedAt { get; set; }
}
