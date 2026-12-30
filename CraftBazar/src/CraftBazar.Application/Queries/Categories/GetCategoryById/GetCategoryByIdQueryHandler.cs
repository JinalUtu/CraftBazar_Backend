using CraftBazar.Application.Common.Exceptions;
using Dapper;

namespace CraftBazar.Application.Queries.Categories.GetCategoryById;

public sealed class GetCategoryByIdQueryHandler : IQueryHandler<GetCategoryByIdQuery, CategoryResponseDto>
{

    private readonly SqlConnectionProvider _sqlConnectionProvider;
    public GetCategoryByIdQueryHandler(SqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    public async Task<CategoryResponseDto> HandleAsync(GetCategoryByIdQuery query, CancellationToken cancellationToken)
    {
        const string sql = """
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
            AND c.Id = @CategoryId
            ORDER BY c.Id
        """;

        var connection = _sqlConnectionProvider.GetConnection();

        var result = await connection.QuerySingleOrDefaultAsync<CategoryResponseDto>(
            new CommandDefinition(
                sql,
                new { query.CategoryId },
                cancellationToken: cancellationToken
            )
        );

        return result ?? throw new NotFoundException("Category not found.");
    }
}
