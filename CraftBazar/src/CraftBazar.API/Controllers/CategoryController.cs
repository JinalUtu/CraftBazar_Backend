using CraftBazar.API.Common.Models.Responses;
using CraftBazar.Application.Commands.Categories.AddCategory;
using CraftBazar.Application.Commands.Categories.DeleteCategory;
using CraftBazar.Application.Commands.Categories.UpdateCategory;
using CraftBazar.Application.Common.Models.Responses;
using CraftBazar.Application.Queries.Categories.GetCategoryById;
using CraftBazar.Infrastructure.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/categories")]
[Produces("application/json")]
public class CategoryController : ControllerBase
{
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ICommandDispatcher _commandDispatcher;
    public CategoryController(IQueryDispatcher queryDispatcher, ICommandDispatcher commandDispatcher)
    {
        _queryDispatcher = queryDispatcher;
        _commandDispatcher = commandDispatcher;
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<CategoryResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> GetCategories([FromQuery] GetCategoriesQuery query, CancellationToken cancellationToken)
    {
        var response = await _queryDispatcher.SendAsync(query, cancellationToken);
        return Ok(ApiResponse<PagedResponse<CategoryResponseDto>>.SuccessResponse(response, "Categories retrieved successfully"));
    }

    [HttpGet("{categoryId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> GetCategory(int categoryId, CancellationToken cancellationToken)
    {
        var query = new GetCategoryByIdQuery
        {
            CategoryId = categoryId
        };
        var response = await _queryDispatcher.SendAsync(query, cancellationToken);
        return Ok(ApiResponse<CategoryResponseDto>.SuccessResponse(response, "Category retrieved successfully."));
    }

    [HttpPost]
    [Authorize(Roles = nameof(RoleType.Admin))]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> CreateCategory([FromBody] AddCategoryCommand command, CancellationToken cancellationToken)
    {
        await _commandDispatcher.SendAsync(command, cancellationToken);
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Category created successfully"));
    }

    [HttpPatch("{categoryId}")]
    [Authorize(Roles = nameof(RoleType.Admin))]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> UpdateCategory([FromRoute] int categoryId, [FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        command.CategoryId = categoryId;
        await _commandDispatcher.SendAsync(command, cancellationToken);
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Category updated successfully"));
    }

    [HttpDelete("{categoryId}")]
    [Authorize(Roles = nameof(RoleType.Admin))]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> DeleteCategory([FromRoute] int categoryId, CancellationToken cancellationToken)
    {
        var command = new DeleteCategoryCommand
        {
            CategoryId = categoryId
        };
        await _commandDispatcher.SendAsync(command, cancellationToken);
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Category deleted successfully"));
    }
}