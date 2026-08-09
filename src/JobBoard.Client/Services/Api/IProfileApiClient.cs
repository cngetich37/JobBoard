using JobBoard.Client.Shared.Dtos.Profiles;

namespace JobBoard.Client.Services.Api;

public interface IProfileApiClient
{
    Task<JobSeekerProfileDto?> GetJobSeekerProfileAsync(CancellationToken cancellationToken = default);

    Task<bool> UpdateJobSeekerProfileAsync(UpdateJobSeekerProfileRequest request, CancellationToken cancellationToken = default);

    Task<ResumeDto?> UploadResumeAsync(MultipartFormDataContent content, CancellationToken cancellationToken = default);

    Task<bool> DeleteResumeAsync(Guid resumeId, CancellationToken cancellationToken = default);

    Task<EmployerProfileDto?> GetEmployerProfileAsync(CancellationToken cancellationToken = default);

    Task<bool> UpdateEmployerProfileAsync(UpdateEmployerProfileRequest request, CancellationToken cancellationToken = default);
}
