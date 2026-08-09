using JobBoard.Client.Shared.Dtos.Admin;
using JobBoard.Client.Shared.Dtos.Common;

namespace JobBoard.Client.Services.Api;

public interface IAdminApiClient
{
    Task<PaginatedList<AdminUserDto>?> GetUsersAsync(
        string? role = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<bool> DeactivateUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> ReactivateUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<List<SiteSettingDto>?> GetSettingsAsync(CancellationToken cancellationToken = default);

    Task<bool> UpdateSettingAsync(string key, UpdateSiteSettingRequest request, CancellationToken cancellationToken = default);
}
