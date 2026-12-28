using CraftBazar.Application.Common.Exceptions;
using CraftBazar.Application.Repositories;
using CraftBazar.Infrastructure.Enums;

public sealed class UpdateUserApprovalCommandHandler
    : ICommandHandler<UpdateUserApprovalCommand, bool>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserApprovalCommandHandler(
        IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> HandleAsync(
        UpdateUserApprovalCommand command,
        CancellationToken cancellationToken = default)
    {
        // step 1. Get user
        var user = await _userRepository.GetByIdAsync(
            command.UserId,
            cancellationToken);

        if (user is null || user.IsDeleted)
        {
            throw new NotFoundException("User not found.");
        }

        // step 2. Validate requested status
        if (command.ApprovalStatus != ApprovalStatus.Approved &&
            command.ApprovalStatus != ApprovalStatus.Rejected)
        {
            throw new BadRequestException(
                "Only Approved or Rejected status is allowed.");
        }

        // 3. Allow only Seller and Dispatcher
        if (user.RoleId != (int)RoleType.Seller &&
            user.RoleId != (int)RoleType.Dispatcher)
        {
            throw new BadRequestException(
                "Only Seller and Dispatcher accounts can be approved or rejected.");
        }

        // 4. Check current status
        if (user.ApprovalStatus != ApprovalStatus.Pending)
        {
            throw new BadRequestException(
                "This user has already been reviewed.");
        }

        // 5. Update status
        user.ApprovalStatus = command.ApprovalStatus;

        // 6. Save changes
        _userRepository.Update(user);

        await _userRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}