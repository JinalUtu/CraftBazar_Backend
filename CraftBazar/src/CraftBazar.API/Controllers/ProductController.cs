using CraftBazar.API.Common.Models.Responses;
using CraftBazar.Application.Commands.Products.AddProduct;
using CraftBazar.Application.Commands.Products.DeleteProduct;
using CraftBazar.Application.Commands.Products.UpdateProduct;
using CraftBazar.Application.Commands.Products.UpdateProductApproval;
using CraftBazar.Application.Common.Dispatchers;
using CraftBazar.Application.Common.Models.Responses;
using CraftBazar.Application.Queries.Products.GetProducts;
using CraftBazar.Application.Queries.Products.GetProductById;
using CraftBazar.Infrastructure.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/products")]
[Produces("application/json")]
public class ProductController : ControllerBase
{
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ICommandDispatcher _commandDispatcher;

    public ProductController(
        IQueryDispatcher queryDispatcher,
        ICommandDispatcher commandDispatcher)
    {
        _queryDispatcher = queryDispatcher;
        _commandDispatcher = commandDispatcher;
    }

    // Get All Products
    [HttpGet]
    [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.Seller)}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<ProductResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> GetProducts(
        [FromQuery] GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        if (User.IsInRole(nameof(RoleType.Seller)))
        {
            query.SellerId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        var response = await _queryDispatcher.SendAsync(
            query, cancellationToken);

        return Ok(ApiResponse<PagedResponse<ProductResponseDto>>
            .SuccessResponse(response, "Products retrieved successfully."));
    }

    // Get Product By ID
    [HttpGet("{productId}")]
    [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.Seller)}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> GetProduct(
        int productId,
        CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery
        {
            ProductId = productId
        };

        if (User.IsInRole(nameof(RoleType.Seller)))
        {
            query.SellerId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        var response = await _queryDispatcher.SendAsync(
            query, cancellationToken);

        return Ok(ApiResponse<ProductResponseDto>
            .SuccessResponse(response, "Product retrieved successfully."));
    }

    // Add Product
    [HttpPost]
    [Authorize(Roles = nameof(RoleType.Seller))]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> AddProduct(
        [FromBody] AddProductCommand command,
        CancellationToken cancellationToken)
    {
        command.SellerId = int.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        await _commandDispatcher.SendAsync(command, cancellationToken);

        return Ok(ApiResponse<bool>
            .SuccessResponse(true, "Product added successfully and submitted for approval."));
    }

    // Update Product
    [HttpPut("{productId}")]
    [Authorize(Roles = nameof(RoleType.Seller))]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> UpdateProduct(
        [FromRoute] int productId,
        [FromBody] UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        command.ProductId = productId;

        command.SellerId = int.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        await _commandDispatcher.SendAsync(command, cancellationToken);

        return Ok(ApiResponse<bool>
            .SuccessResponse(true, "Product updated successfully."));
    }

    // Delete Product
    [HttpDelete("{productId}")]
    [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.Seller)}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> DeleteProduct(
        int productId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand
        {
            ProductId = productId,
            SellerId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value),
            IsAdmin = User.IsInRole(nameof(RoleType.Admin))
        };

        await _commandDispatcher.SendAsync(command, cancellationToken);

        return Ok(ApiResponse<bool>
            .SuccessResponse(true, "Product deleted successfully."));
    }

    // Approve / Reject Product
    [HttpPatch("{productId}/approval")]
    [Authorize(Roles = nameof(RoleType.Admin))]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> UpdateProductApproval(
        int productId,
        [FromBody] UpdateProductApprovalCommand command,
        CancellationToken cancellationToken)
    {
        command.ProductId = productId;

        await _commandDispatcher.SendAsync(command, cancellationToken);

        return Ok(ApiResponse<bool>
            .SuccessResponse(true, "Product approval status updated successfully."));
    }
}