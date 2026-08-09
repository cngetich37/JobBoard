namespace JobBoard.Client.Shared.Dtos.Profiles;

public class EmployerProfileDto
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyDescription { get; set; }
    public string? LogoUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? Industry { get; set; }
}
