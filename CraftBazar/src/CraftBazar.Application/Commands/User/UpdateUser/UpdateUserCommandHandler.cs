using CraftBazar.Application.Common.Exceptions;
using CraftBazar.Application.Repositories;

public sealed class UpdateUserCommandHandler
    : ICommandHandler<UpdateUserCommand, bool>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> HandleAsync(
        UpdateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(
            command.UserId,
            cancellationToken);

        if (user is null || user.IsDeleted)
            throw new NotFoundException("User not found.");

        if (!string.IsNullOrWhiteSpace(command.FirstName))
            user.FirstName = command.FirstName;

        if (!string.IsNullOrWhiteSpace(command.LastName))
            user.LastName = command.LastName;

        if (!string.IsNullOrWhiteSpace(command.Email))
            user.Email = command.Email;

        _userRepository.Update(user);

        await _userRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}