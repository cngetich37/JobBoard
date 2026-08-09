using JobBoard.Client.Shared.Dtos.Applications;
using JobBoard.Client.Shared.Dtos.Common;

namespace JobBoard.Client.Services.Api;

public interface IApplicationApiClient
{
    Task<Guid?> ApplyToJobAsync(ApplyToJobRequest request, CancellationToken cancellationToken = default);

    Task<PaginatedList<MyApplicationDto>?> GetMyApplicationsAsync(
        string? status = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<bool> WithdrawApplicationAsync(Guid applicationId, CancellationToken cancellationToken = default);

    Task<bool> UpdateApplicationStatusAsync(Guid applicationId, UpdateApplicationStatusRequest request, CancellationToken cancellationToken = default);
}
