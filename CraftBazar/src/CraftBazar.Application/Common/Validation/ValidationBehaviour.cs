using FluentValidation;
using FluentValidation.Results;

public class ValidationBehaviour<TRequest>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehaviour(
        IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task ValidateAsync(
        TRequest request,
        CancellationToken cancellationToken = default)
    {
        var context = new ValidationContext<TRequest>(request);

        var failures = new List<ValidationFailure>();

        foreach (var validator in _validators)
        {
            var result = await validator.ValidateAsync(
                context, cancellationToken);

            failures.AddRange(result.Errors);
        }

        if (failures.Count > 0)
            throw new ValidationException(failures);
    }
}