namespace JobBoard.Client.Shared.Dtos.Categories;

public class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public Guid? ParentCategoryId { get; set; }
}
