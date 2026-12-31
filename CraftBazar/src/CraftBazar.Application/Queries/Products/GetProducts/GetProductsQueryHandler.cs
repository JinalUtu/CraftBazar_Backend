using Dapper;
using CraftBazar.Application.Common.Models.Responses;

namespace CraftBazar.Application.Queries.Products.GetProducts;

public sealed class GetProductsQueryHandler
    : IQueryHandler<GetProductsQuery, PagedResponse<ProductResponseDto>>
{
    private readonly SqlConnectionProvider _sqlConnectionProvider;

    public GetProductsQueryHandler(
        SqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<PagedResponse<ProductResponseDto>> HandleAsync(
        GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        var connection = _sqlConnectionProvider.GetConnection();
        var offset = (query.PageNumber - 1) * query.PageSize;

        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Products p
            WHERE p.IsDeleted = 0
                AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
                AND (@SellerId IS NULL OR p.SellerId = @SellerId)
                AND (@ApprovalStatus IS NULL OR p.ApprovalStatus = @ApprovalStatus)
                AND (
                    @SearchTerm IS NULL
                    OR p.Name LIKE '%' + @SearchTerm + '%'
                );

            SELECT
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.StockQuantity,
                p.ImageUrl,
                p.CategoryId,
                c.Name AS CategoryName,
                p.SellerId,
                p.ApprovalStatus,
                p.CreatedDate
            FROM dbo.Products p
            INNER JOIN dbo.Categories c
                ON c.Id = p.CategoryId
            WHERE p.IsDeleted = 0
              AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
              AND (@SellerId IS NULL OR p.SellerId = @SellerId)
              AND (@ApprovalStatus IS NULL OR p.ApprovalStatus = @ApprovalStatus)
              AND (
                    @SearchTerm IS NULL
                    OR p.Name LIKE '%' + @SearchTerm + '%'
                  )
            ORDER BY
                CASE WHEN @SortBy = 1 THEN p.CreatedDate END DESC,
                CASE WHEN @SortBy = 2 THEN p.Price END ASC,
                CASE WHEN @SortBy = 3 THEN p.Price END DESC,
                p.Id DESC
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY;
            """;

        var parameters = new
        {
            query.CategoryId,
            query.SellerId,
            ApprovalStatus = query.ApprovalStatus.HasValue
        ? (int?)query.ApprovalStatus.Value
        : null,
            query.SearchTerm,
            Offset = offset,
            SortBy = (int)query.SortBy,
            query.PageSize
        };



        using var result = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                parameters,
                cancellationToken: cancellationToken));

        var totalRecords = await result.ReadSingleAsync<int>();

        var products = (await result.ReadAsync<ProductResponseDto>())
            .ToList();

        var totalPages = (int)Math.Ceiling(
            (double)totalRecords / query.PageSize);

        return new PagedResponse<ProductResponseDto>
        {
            Items = products,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }
}