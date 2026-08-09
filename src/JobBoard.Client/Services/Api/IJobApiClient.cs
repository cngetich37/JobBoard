using JobBoard.Client.Shared.Dtos.Jobs;
using JobBoard.Client.Shared.Dtos.Common;

namespace JobBoard.Client.Services.Api;

public interface IJobApiClient
{
    Task<PaginatedList<JobPostSummaryDto>?> SearchJobsAsync(
        string? keyword = null,
        Guid? categoryId = null,
        string? city = null,
        bool? isRemote = null,
        string? employmentType = null,
        decimal? salaryMin = null,
        decimal? salaryMax = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<JobPostDetailDto?> GetJobByIdAsync(Guid jobId, CancellationToken cancellationToken = default);

    Task<Guid?> CreateJobPostAsync(CreateJobPostRequest request, CancellationToken cancellationToken = default);

    Task<bool> UpdateJobPostAsync(Guid jobId, UpdateJobPostRequest request, CancellationToken cancellationToken = default);

    Task<bool> PublishJobPostAsync(Guid jobId, CancellationToken cancellationToken = default);

    Task<bool> CloseJobPostAsync(Guid jobId, CancellationToken cancellationToken = default);

    Task<bool> DeleteJobPostAsync(Guid jobId, CancellationToken cancellationToken = default);

    Task<PaginatedList<JobBoard.Client.Shared.Dtos.Applications.ApplicantSummaryDto>?> GetApplicantsForJobAsync(
        Guid jobId,
        string? status = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
}
