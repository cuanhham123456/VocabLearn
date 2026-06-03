using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Partner;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu khách hàng (Người học)
    /// </summary>
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Danh sách + tìm kiếm + phân trang
        /// </summary>
        public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@searchValue", input.SearchValue);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM Customers
                WHERE (@searchValue = ''
                       OR FullName LIKE '%' + @searchValue + '%'
                       OR Email LIKE '%' + @searchValue + '%'
                       OR Phone LIKE '%' + @searchValue + '%')
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT *
                    FROM Customers
                    WHERE (@searchValue = ''
                           OR FullName LIKE '%' + @searchValue + '%'
                           OR Email LIKE '%' + @searchValue + '%'
                           OR Phone LIKE '%' + @searchValue + '%')
                    ORDER BY FullName
                ";
            }
            else
            {
                sqlData = @"
                    SELECT *
                    FROM Customers
                    WHERE (@searchValue = ''
                           OR FullName LIKE '%' + @searchValue + '%'
                           OR Email LIKE '%' + @searchValue + '%'
                           OR Phone LIKE '%' + @searchValue + '%')
                    ORDER BY FullName
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<Customer>(sqlData, parameters);

            return new PagedResult<Customer>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Lấy 1 khách hàng theo ID
        /// </summary>
        public async Task<Customer?> GetAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT *
                FROM Customers
                WHERE CustomerID = @id
            ";

            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { id });
        }

        /// <summary>
        /// Thêm khách hàng
        /// </summary>
        public async Task<int> AddAsync(Customer data)
        {
            using var connection = OpenConnection();

            string sql = @"
                INSERT INTO Customers
                (FullName, BirthDate, Phone, Email, IsLocked)
                VALUES
                (@FullName, @BirthDate, @Phone, @Email, @IsLocked);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật khách hàng
        /// </summary>
        public async Task<bool> UpdateAsync(Customer data)
        {
            using var connection = OpenConnection();

            string sql = @"
                UPDATE Customers
                SET FullName = @FullName,
                    BirthDate = @BirthDate,
                    Phone = @Phone,
                    Email = @Email,
                    IsLocked = @IsLocked
                WHERE CustomerID = @CustomerID
            ";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa khách hàng
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                DELETE FROM Customers
                WHERE CustomerID = @id
            ";

            int rows = await connection.ExecuteAsync(sql, new { id });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra khách hàng có dữ liệu liên quan
        /// </summary>
        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*) FROM QuizResults WHERE CustomerID = @id
                UNION ALL
                SELECT COUNT(*) FROM LearningProgress WHERE CustomerID = @id
                UNION ALL
                SELECT COUNT(*) FROM LearningHistory WHERE CustomerID = @id
            ";

            var counts = await connection.QueryAsync<int>(sql, new { id });
            return counts.Sum() > 0;
        }

        /// <summary>
        /// Kiểm tra email khách hàng đã tồn tại (bỏ qua khách hàng với id chỉ định)
        /// </summary>
        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*)
                FROM Customers
                WHERE Email = @Email AND CustomerID <> @Id
            ";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email, Id = id });
            return count == 0;
        }
    }
}
