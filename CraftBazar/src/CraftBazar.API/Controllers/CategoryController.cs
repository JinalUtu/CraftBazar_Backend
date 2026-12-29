using CraftBazar.API.Common.Models.Responses;
using CraftBazar.Application.Common.Models.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/categories")]
[Produces("application/json")]
public class CategoryController : ControllerBase
{
    private readonly IQueryDispatcher _queryDispatcher;
    public CategoryController(IQueryDispatcher queryDispatcher)
    {
        _queryDispatcher = queryDispatcher;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult> GetCategories([FromQuery] GetCategoriesQuery query, CancellationToken cancellationToken)
    {
        var response = await _queryDispatcher.SendAsync(query, cancellationToken);
        return Ok(ApiResponse<PagedResponse<CategoryResponseDto>>.SuccessResponse(response, "Categories retrieved scuccessfully"));
    }
}