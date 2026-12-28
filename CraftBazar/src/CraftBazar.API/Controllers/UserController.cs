using CraftBazar.API.Common.Models.Responses;
using CraftBazar.Infrastructure.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/users")]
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
    [Authorize(Roles = nameof(RoleType.Admin))]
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
}