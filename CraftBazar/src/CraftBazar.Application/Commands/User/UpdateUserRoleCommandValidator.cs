using FluentValidation;

public sealed class UpdateUserRoleCommandValidator
    : AbstractValidator<UpdateUserRoleCommand>
{
    public UpdateUserRoleCommandValidator()
    {
        RuleFor(command => command.RoleId)
            .GreaterThan(0);
    }
}
