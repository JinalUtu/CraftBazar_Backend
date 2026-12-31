using CraftBazar.Application.AppServices.Contracts;
using CraftBazar.Application.Common.Exceptions;
using CraftBazar.Application.Repositories;
using CraftBazar.Infrastructure.Entities;
using CraftBazar.Infrastructure.Enums;

namespace CraftBazar.Application.Commands.Authentication.Register;

public sealed class RegisterCommandHandler
    : ICommandHandler<RegisterCommand, int>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IRoleRepository _roleRepository;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IPasswordService passwordService,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _roleRepository = roleRepository;
    }

    public async Task<int> HandleAsync(
        RegisterCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Check whether email already exists
        var emailExists = await _userRepository.EmailExistsAsync(
            command.Email,
            cancellationToken);

        if (emailExists)
        {
            throw new ConflictException("Email is already registered.");
        }

        // Check Role Exists
        var roleExists = await _roleRepository.RoleExistsAsync(command.RoleId ?? (int)RoleType.Customer);
        if (!roleExists)
        {
            throw new Exception(
                "Invalid role selected.");
        }

        // Prevent Admin Registration
        if (command.RoleId == 1)
        {
            throw new Exception(
                "Admin registration is not allowed.");
        }

        // 2. Hash the password
        var passwordHash = _passwordService.HashPassword(
            command.Password);

        // Determine approval status
        var approvalStatus = command.RoleId == (int)RoleType.Customer
            ? ApprovalStatus.Approved
            : ApprovalStatus.Pending;

        // 3. Create User entity
        var user = new User
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            Email = command.Email,
            PasswordHash = passwordHash,
            RoleId = command.RoleId ?? (int)RoleType.Customer,
            ApprovalStatus = approvalStatus,
            CreatedDate = DateTime.UtcNow,
            IsDeleted = false
        };

        // 5. Save user
        await _userRepository.AddAsync(user, cancellationToken);

        await _userRepository.SaveChangesAsync(cancellationToken);

        // 6. Return newly created user ID
        return user.Id;
    }
}