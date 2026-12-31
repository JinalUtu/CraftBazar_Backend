using CraftBazar.Application.Common.Models.Responses;
using CraftBazar.Application.Enums;

namespace CraftBazar.Application.Queries.Products.GetCustomerProducts;

public sealed class GetCustomerProductsQuery
    : BaseQueryPagination, IQuery<PagedResponse<CustomerProductResponseDto>>
{
    public int? CategoryId { get; set; }
    public string? SearchTerm { get; set; }
    public ProductSortBy SortBy { get; set; } = ProductSortBy.Newest;
}