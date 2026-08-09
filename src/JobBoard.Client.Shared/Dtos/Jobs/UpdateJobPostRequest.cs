namespace JobBoard.Client.Shared.Dtos.Jobs;

using JobBoard.Client.Shared.Enums;

public class UpdateJobPostRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Responsibilities { get; set; }
    public string? Requirements { get; set; }
    public Guid CategoryId { get; set; }
    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public bool IsRemote { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string SalaryCurrency { get; set; } = "USD";
}
