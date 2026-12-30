using CraftBazar.Infrastructure.Entities.Scaffolded;

namespace CraftBazar.Application.Commands.Categories.AddCategory;

public sealed class AddCategoryCommandHandler : ICommandHandler<AddCategoryCommand, bool>
{
    private readonly ICategoryRepository _categoryRepository;
    public AddCategoryCommandHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    public async Task<bool> HandleAsync(AddCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Name = command.Name,
            Description = command.Description,
            ImageUrl = command.ImageUrl
        };
        await _categoryRepository.AddAsync(category, cancellationToken);
        await _categoryRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
