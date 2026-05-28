using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Security;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu liên quan đến tài khoản khách hàng
    /// </summary>
    public class UserAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        public UserAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Kiểm tra đăng nhập cho nhân viên (Admin)
        /// </summary>
        public async Task<UserAccount?> AuthorizeEmployeeAsync(string userName, string password)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT 
                    CAST(EmployeeID AS VARCHAR) AS UserId,
                    Email AS UserName,
                    FullName AS DisplayName,
                    Email,
                    Photo,
                    RoleNames
                FROM Employees
                WHERE Email = @userName 
                  AND Password = @password
                  AND IsWorking = 1
            ";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { userName, password });
        }

        /// <summary>
        /// Kiểm tra đăng nhập cho khách hàng (Ngưới học)
        /// </summary>
        public async Task<UserAccount?> AuthorizeCustomerAsync(string userName, string password)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT 
                    CAST(CustomerID AS VARCHAR) AS UserId,
                    Email AS UserName,
                    FullName AS DisplayName,
                    Email,
                    '' AS Photo,
                    'Customer' AS RoleNames
                FROM Customers
                WHERE Email = @userName 
                  AND Password = @password
                  AND IsLocked = 0
            ";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { userName, password });
        }

        /// <summary>
        /// Đổi mật khẩu nhân viên
        /// </summary>
        public async Task<bool> ChangeEmployeePasswordAsync(string userName, string password)
        {
            using var connection = OpenConnection();

            string sql = @"
                UPDATE Employees
                SET Password = @password
                WHERE Email = @userName
            ";

            int rows = await connection.ExecuteAsync(sql, new { userName, password });
            return rows > 0;
        }

        /// <summary>
        /// Đổi mật khẩu khách hàng
        /// </summary>
        public async Task<bool> ChangeCustomerPasswordAsync(string userName, string password)
        {
            using var connection = OpenConnection();

            string sql = @"
                UPDATE Customers
                SET Password = @password
                WHERE Email = @userName
            ";

            int rows = await connection.ExecuteAsync(sql, new { userName, password });
            return rows > 0;
        }

        /// <summary>
        /// Lấy tài khoản theo email
        /// </summary>
        public async Task<UserAccount?> GetByEmailAsync(string email)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT 
                    CAST(EmployeeID AS VARCHAR) AS UserId,
                    Email AS UserName,
                    FullName AS DisplayName,
                    Email,
                    Photo,
                    RoleNames
                FROM Employees
                WHERE Email = @email
            ";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { email });
        }

        /// <summary>
        /// Cập nhật vai trò
        /// </summary>
        public async Task<bool> UpdateRoleAsync(string email, List<string> roles)
        {
            roles ??= new List<string>();

            roles = roles
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Select(r => r.Trim().ToLower())
                .Distinct()
                .ToList();

            string? roleString = roles.Count == 0
                ? null
                : string.Join(",", roles);

            using var connection = OpenConnection();

            string sql = @"
                UPDATE Employees
                SET RoleNames = @RoleNames
                WHERE Email = @Email
            ";

            int rows = await connection.ExecuteAsync(sql, new
            {
                Email = email,
                RoleNames = roleString
            });

            return rows > 0;
        }
    }
}
