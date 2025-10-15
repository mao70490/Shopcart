using Microsoft.Data.SqlClient;
using Shopcart.Interface;
using Shopcart.Models;
using System.Data;
using Dapper;

namespace Shopcart.Service
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connStr;
        public UserRepository(IConfiguration config)
        {
            _connStr = config.GetConnectionString("DefaultConnection")!;
        }

        private IDbConnection CreateConn() => new SqlConnection(_connStr);

        public async Task<User?> GetByEmailAsync(string email)
        {
            using var conn = CreateConn();
            const string sql = "SELECT TOP 1 * FROM dbo.Users WHERE Email = @Email";
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            using var conn = CreateConn();
            const string sql = "SELECT * FROM dbo.Users WHERE Id = @Id";
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(User user)
        {
            using var conn = CreateConn();
            const string sql = @"INSERT INTO dbo.Users (Email, PasswordHash, Username, CreatedAt)
                                 VALUES (@Email, @PasswordHash, @Username, @CreatedAt)";
            return await conn.ExecuteAsync(sql, user);
        }
    }
}
