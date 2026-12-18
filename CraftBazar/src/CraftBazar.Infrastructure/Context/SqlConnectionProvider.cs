using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

public class SqlConnectionProvider
{
    private readonly string _connectionString;
    public SqlConnectionProvider(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Database connection string not found.");
    }
    public IDbConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }

}