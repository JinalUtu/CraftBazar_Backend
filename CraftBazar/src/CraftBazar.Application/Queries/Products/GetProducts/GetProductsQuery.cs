using CraftBazar.Application.Common.Models.Responses;
using CraftBazar.Application.Enums;
using CraftBazar.Infrastructure.Enums;

public sealed class GetProductsQuery : BaseQueryPagination,
    IQuery<PagedResponse<ProductResponseDto>>
{
    public int? CategoryId { get; set; }
    public string? SearchTerm { get; set; }
    public int? SellerId { get; set; }
    public ApprovalStatus? ApprovalStatus { get; set; }
    public ProductSortBy SortBy { get; set; } = ProductSortBy.Newest;
}