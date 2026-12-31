using CraftBazar.API.Common.Models.Responses;
using CraftBazar.Infrastructure.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CraftBazar.Application.Users.DTOs;
using System.Security.Claims;

[ApiController]
[Route("api/users")]
[Produces("application/json")]
public class UserController : ControllerBase
{
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ICommandDispatcher _commandDispatcher;
    public UserController(IQueryDispatcher queryDispatcher, ICommandDispatcher commandDispatcher)
    {
        _queryDispatcher = queryDispatcher;
        _commandDispatcher = commandDispatcher;
    }

    [HttpGet]
    [Authorize(Roles = nameof(RoleType.Admin))]
    [ProducesResponseType(typeof(ApiResponse<List<UserResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> GetAllUsers(
        [FromQuery] GetUsersQuery query,
        CancellationToken cancellationToken)
    {
        var response = await _queryDispatcher.SendAsync(
            query,
            cancellationToken);

        return Ok(
            ApiResponse<List<UserResponseDto>>.SuccessResponse(
                response,
                "Users retrieved successfully."));
    }

    [HttpPut("{userId}/approval")]
    [Authorize(Roles = nameof(RoleType.Admin))]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateUserApproval(
    [FromRoute] int userId,
    [FromBody] UpdateUserApprovalCommand command,
    CancellationToken cancellationToken)
    {
        command.UserId = userId;

        await _commandDispatcher.SendAsync(
            command,
            cancellationToken);

        return Ok(
            ApiResponse<bool>.SuccessResponse(
                true,
                "User approval status updated successfully."));
    }

    [HttpPatch("{userId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateUser(
    [FromRoute] int userId,
    [FromBody] UpdateUserCommand command,
    CancellationToken cancellationToken)
    {
        if (!CanManageUser(userId))
            return Forbid();

        command.UserId = userId;

        await _commandDispatcher.SendAsync(command, cancellationToken);

        return Ok(ApiResponse<bool>.SuccessResponse(
            true, "User updated successfully."));
    }

    [HttpPatch("{userId}/role")]
    [Authorize(Roles = nameof(RoleType.Admin))]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateUserRole(
        [FromRoute] int userId,
        [FromBody] UpdateUserRoleCommand command,
        CancellationToken cancellationToken)
    {
        command.UserId = userId;

        await _commandDispatcher.SendAsync(command, cancellationToken);

        return Ok(ApiResponse<bool>.SuccessResponse(
            true, "User role updated successfully."));
    }

    [HttpPatch("{userId}/password")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ChangePassword(
        [FromRoute] int userId,
        [FromBody] ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        if (!IsCurrentUser(userId))
            return Forbid();

        command.UserId = userId;

        await _commandDispatcher.SendAsync(command, cancellationToken);

        return Ok(ApiResponse<bool>.SuccessResponse(
            true, "Password changed successfully."));
    }

    [HttpDelete("{userId}")]
    [Authorize(Roles = nameof(RoleType.Admin))]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteUser(
    int userId,
    CancellationToken cancellationToken)
    {
        await _commandDispatcher.SendAsync(
            new DeleteUserCommand(userId),
            cancellationToken);

        return Ok(ApiResponse<bool>.SuccessResponse(
            true,
            "User deleted successfully."));
    }

    [HttpGet("{userId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> GetUser(
    int userId,
    CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery
        {
            UserId = userId
        };

        var response = await _queryDispatcher.SendAsync(
            query,
            cancellationToken);

        return Ok(
            ApiResponse<UserResponseDto>.SuccessResponse(
                response,
                "User retrieved successfully"));
    }

    private bool CanManageUser(int userId) =>
        User.IsInRole(nameof(RoleType.Admin)) || IsCurrentUser(userId);

    private bool IsCurrentUser(int userId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        return userIdClaim is not null
            && int.TryParse(userIdClaim.Value, out var currentUserId)
            && currentUserId == userId;
    }
}