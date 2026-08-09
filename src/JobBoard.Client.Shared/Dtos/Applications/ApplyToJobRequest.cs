namespace JobBoard.Client.Shared.Dtos.Applications;

public class ApplyToJobRequest
{
    public Guid JobPostId { get; set; }
    public Guid ResumeId { get; set; }
    public string? CoverLetter { get; set; }
}
