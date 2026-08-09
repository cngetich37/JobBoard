namespace JobBoard.Client.Shared.Dtos.Applications;

using JobBoard.Client.Shared.Enums;

public class UpdateApplicationStatusRequest
{
    public ApplicationStatus NewStatus { get; set; }
}
