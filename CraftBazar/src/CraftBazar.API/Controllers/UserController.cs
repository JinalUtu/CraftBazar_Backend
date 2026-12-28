using CraftBazar.API.Common.Models.Responses;
using CraftBazar.Infrastructure.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ICommandDispatcher _commandDispatcher;
    public UserController(IQueryDispatcher queryDispatcher, ICommandDispatcher commandDispatcher)
    {
        _queryDispatcher = queryDispatcher;
        _commandDispatcher = commandDispatcher;
    }

    [HttpGet("users")]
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
}