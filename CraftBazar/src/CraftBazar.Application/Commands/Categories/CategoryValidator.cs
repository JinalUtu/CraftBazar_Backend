using System.Linq.Expressions;
using FluentValidation;

public abstract class CategoryValidator<T>
    : AbstractValidator<T>
    where T : class
{
    protected void ValidateCategoryFields(
        Expression<Func<T, string>> name,
        Expression<Func<T, string?>> description,
        Expression<Func<T, string?>> imageUrl)
    {
        RuleFor(name)
            .NotEmpty()
            .WithMessage("Category name is required.")
            .MaximumLength(100)
            .WithMessage("Category name cannot exceed 100 characters.");

        RuleFor(description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters.");

        RuleFor(imageUrl)
            .MaximumLength(500)
            .WithMessage("Image URL cannot exceed 500 characters.");
    }
}