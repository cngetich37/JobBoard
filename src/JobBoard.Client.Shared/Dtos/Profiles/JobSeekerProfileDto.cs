namespace JobBoard.Client.Shared.Dtos.Profiles;

public class JobSeekerProfileDto
{
    public Guid Id { get; set; }
    public string? Headline { get; set; }
    public string? Bio { get; set; }
    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public int? YearsOfExperience { get; set; }
    public List<ResumeDto> Resumes { get; set; } = [];
}
