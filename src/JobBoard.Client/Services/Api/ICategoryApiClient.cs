using JobBoard.Client.Shared.Dtos.Categories;

namespace JobBoard.Client.Services.Api;

public interface ICategoryApiClient
{
    Task<List<CategoryDto>?> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<Guid?> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);

    Task<bool> UpdateCategoryAsync(Guid categoryId, UpdateCategoryRequest request, CancellationToken cancellationToken = default);

    Task<bool> DeleteCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
