using CraftBazar.Application.Common.Exceptions;

namespace CraftBazar.Application.Commands.Categories.DeleteCategory;

public sealed class DeleteCategoryCommandHandler : ICommandHandler<DeleteCategoryCommand, bool>
{
    private readonly ICategoryRepository _categoryRepository;
    public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<bool> HandleAsync(DeleteCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(command.CategoryId);
        if (category is null || category.IsDeleted)
        {
            throw new NotFoundException("Category not found.");
        }
        category.IsDeleted = true;

        _categoryRepository.Update(category);

        await _categoryRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
