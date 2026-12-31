using CraftBazar.Application.Common.Models.Responses;
using CraftBazar.Application.Queries.Products.GetCustomerProducts;
using CraftBazar.Application.Queries.Products.GetCustomerProductById;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CraftBazar.API.Common.Models.Responses;
using CraftBazar.Application.Common.Exceptions;

[ApiController]
[Route("api/customer/products")]
[Produces("application/json")]
// [Authorize(Roles = nameof(RoleType.Customer))]
[Authorize]
public class CustomerProductController : ControllerBase
{
    private readonly IQueryDispatcher _queryDispatcher;

    public CustomerProductController(IQueryDispatcher queryDispatcher)
    {
        _queryDispatcher = queryDispatcher;
    }

    // GET: api/customer/products
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<CustomerProductResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts(
        [FromQuery] GetCustomerProductsQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _queryDispatcher.SendAsync(query, cancellationToken);
        return Ok(ApiResponse<PagedResponse<CustomerProductResponseDto>>.SuccessResponse(data: result, "Products retrieved successfully."));
    }

    // GET: api/customer/products/{productId}
    [HttpGet("{productId}")]
    [ProducesResponseType(typeof(ApiResponse<CustomerProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProduct(
        int productId,
        CancellationToken cancellationToken)
    {
        var query = new GetCustomerProductByIdQuery
        {
            ProductId = productId
        };

        var result = await _queryDispatcher.SendAsync(query, cancellationToken);

        if (result is null)
            throw new NotFoundException("Product not found.");

        return Ok(ApiResponse<CustomerProductResponseDto>.SuccessResponse(data: result, "Product retrieved successfully."));
    }
}