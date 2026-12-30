using CraftBazar.Application.Common.Exceptions;

namespace CraftBazar.Application.Commands.Categories.UpdateCategory;

public sealed class UpdateCategoryCommandHandler : ICommandHandler<UpdateCategoryCommand, bool>
{
    private readonly ICategoryRepository _categoryRepository;
    public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    public async Task<bool> HandleAsync(UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(command.CategoryId, cancellationToken);
        if (category is null || category.IsDeleted)
            throw new NotFoundException("Category not found.");

        if (!string.IsNullOrWhiteSpace(command.Name))
            category.Name = command.Name;

        if (!string.IsNullOrWhiteSpace(command.Description))
            category.Description = command.Description;

        if (!string.IsNullOrWhiteSpace(command.ImageUrl))
            category.ImageUrl = command.ImageUrl;

        _categoryRepository.Update(category);

        await _categoryRepository.SaveChangesAsync(cancellationToken);

        return true;


    }
}
