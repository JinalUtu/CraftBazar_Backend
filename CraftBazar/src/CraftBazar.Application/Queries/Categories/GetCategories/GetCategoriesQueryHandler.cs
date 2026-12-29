
using Dapper;
using CraftBazar.Application.Common.Models.Responses;

namespace CraftBazar.Application.Queries.Categories.GetCategories;

public sealed class GetCategoriesQueryHandler
    : IQueryHandler<GetCategoriesQuery, PagedResponse<CategoryResponseDto>>
{
    private readonly SqlConnectionProvider _sqlConnectionProvider;

    public GetCategoriesQueryHandler(
        SqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<PagedResponse<CategoryResponseDto>> HandleAsync(
        GetCategoriesQuery query,
        CancellationToken cancellationToken)
    {
        const string sql = """
                SELECT COUNT(1)
                FROM dbo.Categories
                WHERE IsDeleted = 0;

                SELECT
                    c.Id,
                    c.Name,
                    c.Description,
                    c.ImageUrl,
                    (
                        SELECT COUNT(1)
                        FROM dbo.Products p
                        WHERE p.CategoryId = c.Id
                        AND p.IsDeleted = 0
                    ) AS TotalProducts
                FROM dbo.Categories c
                WHERE c.IsDeleted = 0
                ORDER BY c.Id
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
            """;

        var parameters = new
        {
            Offset = (query.PageNumber - 1) * query.PageSize,
            query.PageSize
        };

        using var connection = _sqlConnectionProvider.GetConnection();

        using var result = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                parameters,
                cancellationToken: cancellationToken));

        var totalRecords = await result.ReadSingleAsync<int>();

        var categories = (await result.ReadAsync<CategoryResponseDto>())
            .ToList();

        var totalPages = (int)Math.Ceiling(
            (double)totalRecords / query.PageSize);

        return new PagedResponse<CategoryResponseDto>
        {
            Items = categories.AsList(),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }
}
