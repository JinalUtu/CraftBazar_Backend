namespace CraftBazar.Application.Commands.Categories.DeleteCategory;

public sealed class DeleteCategoryCommand : ICommand<bool>
{
    public int CategoryId { get; set; }
}
