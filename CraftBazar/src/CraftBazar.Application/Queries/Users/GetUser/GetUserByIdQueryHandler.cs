
using CraftBazar.Application.Common.Exceptions;
using CraftBazar.Application.Users.DTOs;
using Dapper;

public class GetUserByIdQueryHandler
    : IQueryHandler<GetUserByIdQuery, UserResponseDto>
{
    private readonly SqlConnectionProvider _sqlConnectionProvider;

    public GetUserByIdQueryHandler(
        SqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<UserResponseDto> HandleAsync(
        GetUserByIdQuery query,
        CancellationToken cancellationToken)
    {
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
            WHERE u.Id = @UserId;
            """;

        using var connection = _sqlConnectionProvider.GetConnection();

        var result = await connection.QuerySingleOrDefaultAsync<UserResponseDto>(
            new CommandDefinition(
                sql,
                new { query.UserId },
                cancellationToken: cancellationToken
            )
        );

        return result
     ?? throw new NotFoundException("User not found.");
    }
}
