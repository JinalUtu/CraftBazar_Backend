using CraftBazar.Application.AppServices.Contracts;
using CraftBazar.Application.Common.Exceptions;
using CraftBazar.Application.Repositories;
using CraftBazar.Infrastructure.Enums;

namespace CraftBazar.Application.Commands.Authentication.Login;

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, LoginResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IJwtService _jwtService;
    public LoginCommandHandler(IUserRepository userRepository, IPasswordService passwordService, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _jwtService = jwtService;
    }
    public async Task<LoginResponseDto> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        // 1. Get user by email
        var user = await _userRepository.GetByEmailAsync(
            command.Email,
            cancellationToken);

        // 2. Check whether user exists
        if (user is null)
        {
            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        // 3. Verify password
        var isPasswordValid = _passwordService.VerifyPassword(
            command.Password,
            user.PasswordHash);

        if (!isPasswordValid)
        {
            throw new UnauthorizedException(
                "Invalid email or password.");
        }
        // Check approval status
        if (user.ApprovalStatus == ApprovalStatus.Pending)
        {
            throw new ForbiddenException(
                "Your account is waiting for admin approval.");
        }

        if (user.ApprovalStatus == ApprovalStatus.Rejected)
        {
            throw new ForbiddenException(
                "Your account registration has been rejected.");
        }
        // 4. Generate JWT token
        var token = _jwtService.GenerateToken(user);

        // 5. Return login response
        return new LoginResponseDto
        {
            Token = token
        };
    }
}