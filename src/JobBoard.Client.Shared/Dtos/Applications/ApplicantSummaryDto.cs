namespace JobBoard.Client.Shared.Dtos.Applications;

using JobBoard.Client.Shared.Enums;

public class ApplicantSummaryDto
{
    public Guid Id { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
    public string? ApplicantEmail { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTimeOffset AppliedAt { get; set; }
}
