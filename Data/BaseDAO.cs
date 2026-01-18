using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace BiProject.Data
{
    public abstract class BaseDAO
    {
        protected readonly IConfiguration _configuration;
        protected readonly string _connectionString;

        protected BaseDAO(IConfiguration configuration, string connectionName)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString(connectionName) 
                                ?? throw new ArgumentException($"Connection string '{connectionName}' not found.");
        }

        protected IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? param = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<T>(sql, param, commandType: commandType);
        }

        protected async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? param = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<T>(sql, param, commandType: commandType);
        }

        protected async Task<int> ExecuteAsync(string sql, object? param = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using var connection = CreateConnection();
            return await connection.ExecuteAsync(sql, param, commandType: commandType);
        }
    }
}
