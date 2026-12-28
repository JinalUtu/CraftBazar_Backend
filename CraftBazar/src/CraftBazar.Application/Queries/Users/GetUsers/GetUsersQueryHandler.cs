using CraftBazar.Application.Users.DTOs;
using Dapper;

namespace CraftBazar.Application.Queries.User;

public sealed class GetUsersQueryHandler
    : IQueryHandler<GetUsersQuery, List<UserResponseDto>>
{
    private readonly SqlConnectionProvider _connectionProvider;

    public GetUsersQueryHandler(
        SqlConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public async Task<List<UserResponseDto>> HandleAsync(
        GetUsersQuery query,
        CancellationToken cancellationToken = default)
    {
        var parameters = new
        {
            RoleId = query.RoleId,
            ApprovalStatus = query.ApprovalStatus.HasValue
                ? (int?)query.ApprovalStatus.Value
                : null
        };

        const string sql = """
            SELECT
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email,
                r.Name AS RoleName,
                CASE u.ApprovalStatus
                    WHEN 1 THEN 'Pending'
                    WHEN 2 THEN 'Approved'
                    WHEN 3 THEN 'Rejected'
                    ELSE 'Unknown'
                END AS ApprovalStatus
            FROM Users u
            INNER JOIN Roles r ON u.RoleId = r.Id
            WHERE
                (@RoleId IS NULL OR u.RoleId = @RoleId)
                AND
                (@ApprovalStatus IS NULL OR u.ApprovalStatus = @ApprovalStatus)
                AND u.IsDeleted = 0;
            """;

        using var connection = _connectionProvider.GetConnection();

        var result = await connection.QueryAsync<UserResponseDto>(
            sql,
            parameters);

        return result.AsList();
    }
}