using Dapper;
using CraftBazar.Application.Common.Exceptions;

namespace CraftBazar.Application.Queries.Products.GetProductById;

public sealed class GetProductByIdQueryHandler
    : IQueryHandler<GetProductByIdQuery, ProductResponseDto>
{
    private readonly SqlConnectionProvider _sqlConnectionProvider;

    public GetProductByIdQueryHandler(
        SqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<ProductResponseDto> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        const string sql = """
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
            WHERE p.Id = @ProductId
              AND p.IsDeleted = 0
              AND (@SellerId IS NULL OR p.SellerId = @SellerId);
            """;

        using var connection = _sqlConnectionProvider.GetConnection();

        var product = await connection.QuerySingleOrDefaultAsync<ProductResponseDto>(
            new CommandDefinition(
                sql,
                new
                {
                    query.ProductId,
                    query.SellerId
                },
                cancellationToken: cancellationToken));

        return product
            ?? throw new NotFoundException("Product not found.");
    }
}