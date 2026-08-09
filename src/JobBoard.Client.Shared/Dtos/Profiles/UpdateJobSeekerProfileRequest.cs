namespace JobBoard.Client.Shared.Dtos.Profiles;

public class UpdateJobSeekerProfileRequest
{
    public string? Headline { get; set; }
    public string? Bio { get; set; }
    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public int? YearsOfExperience { get; set; }
}
