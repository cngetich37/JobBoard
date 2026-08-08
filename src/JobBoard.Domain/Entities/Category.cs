using JobBoard.Domain.Entities.Common;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Represents a category for job postings.
/// </summary>
public class Category : BaseEntity
{
    /// <summary>
    /// The name of the category.
    /// </summary>
    public string Name { get; set; } = default!;

    /// <summary>
    /// The ID of the parent category, if this is a subcategory.
    /// </summary>
    public Guid? ParentCategoryId { get; set; }

    /// <summary>
    /// The parent category, if this is a subcategory.
    /// </summary>
    public Category? ParentCategory { get; set; }

    /// <summary>
    /// The collection of subcategories under this category.
    /// </summary>
    public ICollection<Category> SubCategories { get; set; } = [];
}
