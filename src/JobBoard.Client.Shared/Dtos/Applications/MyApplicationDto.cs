namespace JobBoard.Client.Shared.Dtos.Applications;

using JobBoard.Client.Shared.Enums;

public class MyApplicationDto
{
    public Guid Id { get; set; }
    public Guid JobPostId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; }
    public DateTimeOffset AppliedAt { get; set; }
}
