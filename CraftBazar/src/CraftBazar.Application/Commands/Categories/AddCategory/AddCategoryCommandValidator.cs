using CraftBazar.Application.Commands.Categories.AddCategory;
public sealed class AddCategoryCommandValidator
    : CategoryValidator<AddCategoryCommand>
{
    public AddCategoryCommandValidator()
    {
        ValidateCategoryFields(
            x => x.Name,
            x => x.Description,
            x => x.ImageUrl);
    }
}