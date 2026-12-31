using CraftBazar.Application.Common.Exceptions;
using CraftBazar.Application.Repositories;

public sealed class UpdateUserRoleCommandHandler
    : ICommandHandler<UpdateUserRoleCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;

    public UpdateUserRoleCommandHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }

    public async Task<bool> HandleAsync(
        UpdateUserRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(
            command.UserId,
            cancellationToken);

        if (user is null || user.IsDeleted)
            throw new NotFoundException("User not found.");

        if (!await _roleRepository.RoleExistsAsync(command.RoleId))
            throw new BadRequestException("Invalid role selected.");

        user.RoleId = command.RoleId;
        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
