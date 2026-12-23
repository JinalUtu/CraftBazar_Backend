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

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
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

        // 2. Hash the password
        var passwordHash = _passwordService.HashPassword(
            command.Password);

        // 3. Create User entity
        var user = new User
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            Email = command.Email,
            PasswordHash = passwordHash,

            // 4. Assign default Customer role
            RoleId = (int)RoleType.Customer,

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