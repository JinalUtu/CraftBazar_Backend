using CraftBazar.Infrastructure.Enums;
using Dapper;

namespace CraftBazar.Application.Queries.Products.GetCustomerProductById;

public sealed class GetCustomerProductByIdQueryHandler
    : IQueryHandler<GetCustomerProductByIdQuery, CustomerProductResponseDto>
{
    private readonly SqlConnectionProvider _connectionProvider;

    public GetCustomerProductByIdQueryHandler(
        SqlConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public async Task<CustomerProductResponseDto?> HandleAsync(
        GetCustomerProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        using var connection = _connectionProvider.GetConnection();

        var sql = @"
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
            WHERE p.Id = @ProductId
              AND p.IsDeleted = 0
              AND p.ApprovalStatus = @ApprovedStatus;
        ";

        return await connection.QuerySingleOrDefaultAsync<CustomerProductResponseDto>(
            new CommandDefinition(
                sql,
                new
                {
                    query.ProductId,
                    ApprovedStatus = (int)ApprovalStatus.Approved
                },
                cancellationToken: cancellationToken));
    }
}