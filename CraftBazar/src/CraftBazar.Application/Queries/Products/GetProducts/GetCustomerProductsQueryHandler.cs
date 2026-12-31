using CraftBazar.Application.Common.Models.Responses;
using CraftBazar.Infrastructure.Enums;
using Dapper;

namespace CraftBazar.Application.Queries.Products.GetCustomerProducts;

public sealed class GetCustomerProductsQueryHandler
    : IQueryHandler<GetCustomerProductsQuery, PagedResponse<CustomerProductResponseDto>>
{
    private readonly SqlConnectionProvider _connectionProvider;

    public GetCustomerProductsQueryHandler(
        SqlConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public async Task<PagedResponse<CustomerProductResponseDto>> HandleAsync(
        GetCustomerProductsQuery query,
        CancellationToken cancellationToken)
    {
        var connection = _connectionProvider.GetConnection();

        var offset = (query.PageNumber - 1) * query.PageSize;
        Console.WriteLine("searchTerm" + query.SearchTerm);

        var sql = @"
            SELECT COUNT(1)
            FROM dbo.Products p
            WHERE p.IsDeleted = 0
                AND p.ApprovalStatus = @ApprovedStatus
                AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
                AND (@SearchTerm IS NULL OR p.Name LIKE '%' + @SearchTerm + '%');

            SELECT
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.StockQuantity,
                p.ImageUrl,
                p.CategoryId,
                c.Name AS CategoryName
            FROM dbo.Products p
            INNER JOIN dbo.Categories c ON c.Id = p.CategoryId
            WHERE p.IsDeleted = 0
                AND p.ApprovalStatus = @ApprovedStatus
                AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
                AND (@SearchTerm IS NULL OR p.Name LIKE '%' + @SearchTerm + '%')
            ORDER BY
                CASE WHEN @SortBy = 1 THEN p.CreatedDate END DESC,
                CASE WHEN @SortBy = 2 THEN p.Price END ASC,
                CASE WHEN @SortBy = 3 THEN p.Price END DESC,
                p.Id DESC
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY;
        ";

        using var result = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new
                {
                    ApprovedStatus = (int)ApprovalStatus.Approved,
                    query.CategoryId,
                    query.SearchTerm,
                    SortBy = (int)query.SortBy,
                    Offset = offset,
                    query.PageSize
                },
                cancellationToken: cancellationToken));

        var totalRecords = await result.ReadSingleAsync<int>();

        var products = (await result.ReadAsync<CustomerProductResponseDto>()).ToList();

        return new PagedResponse<CustomerProductResponseDto>
        {
            Items = products,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)query.PageSize)
        };
    }
}