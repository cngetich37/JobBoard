namespace JobBoard.Client.Shared.Dtos.Admin;

public class SiteSettingDto
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
}
