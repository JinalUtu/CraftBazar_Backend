using CraftBazar.API.Common.Models.Responses;
using CraftBazar.Infrastructure.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CraftBazar.Application.Users.DTOs;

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
    int userId,
    UpdateUserApprovalCommand command,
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
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateUser(
    [FromRoute] int userId,
    [FromBody] UpdateUserCommand command,
    CancellationToken cancellationToken)
    {
        command.UserId = userId;

        await _commandDispatcher.SendAsync(command, cancellationToken);

        return Ok(ApiResponse<bool>.SuccessResponse(
            true, "User updated successfully."));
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
}