using CraftBazar.Application.Common.Exceptions;
using CraftBazar.Application.Repositories;

public sealed class DeleteUserCommandHandler
    : ICommandHandler<DeleteUserCommand, bool>
{
    private readonly IUserRepository _userRepository;

    public DeleteUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> HandleAsync(
        DeleteUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(
            command.UserId,
            cancellationToken);

        if (user is null || user.IsDeleted)
            throw new NotFoundException("User not found.");

        user.IsDeleted = true;

        _userRepository.Update(user);
        // _userRepository.Delete(user); - Entirely removed the record

        await _userRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}