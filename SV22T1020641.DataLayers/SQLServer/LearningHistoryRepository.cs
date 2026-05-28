using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Learning;
using SV22T1020641.Models.Common;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu lịch sử học tập
    /// </summary>
    public class LearningHistoryRepository : ILearningHistoryRepository
    {
        private readonly string _connectionString;

        public LearningHistoryRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Thêm lịch sử học tập
        /// </summary>
        public async Task<int> AddAsync(LearningHistory history)
        {
            using var connection = OpenConnection();

            string sql = @"
                INSERT INTO LearningHistory
                (CustomerID, VocabularyID, ActivityType, Detail, Score, CreatedAt)
                VALUES
                (@CustomerID, @VocabularyID, @ActivityType, @Detail, @Score, GETDATE());

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            return await connection.ExecuteScalarAsync<int>(sql, history);
        }

        /// <summary>
        /// Lấy lịch sử của ngưới học
        /// </summary>
        public async Task<PagedResult<LearningHistory>> ListByCustomerAsync(int customerId, PaginationSearchInput input)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@customerId", customerId);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM LearningHistory
                WHERE CustomerID = @customerId
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT lh.*, v.Word, c.FullName AS CustomerName
                    FROM LearningHistory lh
                    JOIN Vocabularies v ON lh.VocabularyID = v.VocabularyID
                    JOIN Customers c ON lh.CustomerID = c.CustomerID
                    WHERE lh.CustomerID = @customerId
                    ORDER BY lh.CreatedAt DESC
                ";
            }
            else
            {
                sqlData = @"
                    SELECT lh.*, v.Word, c.FullName AS CustomerName
                    FROM LearningHistory lh
                    JOIN Vocabularies v ON lh.VocabularyID = v.VocabularyID
                    JOIN Customers c ON lh.CustomerID = c.CustomerID
                    WHERE lh.CustomerID = @customerId
                    ORDER BY lh.CreatedAt DESC
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<LearningHistory>(sqlData, parameters);

            return new PagedResult<LearningHistory>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Lấy lịch sử gần đây
        /// </summary>
        public async Task<List<LearningHistory>> GetRecentAsync(int customerId, int days = 7)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT lh.*, v.Word, c.FullName AS CustomerName
                FROM LearningHistory lh
                JOIN Vocabularies v ON lh.VocabularyID = v.VocabularyID
                JOIN Customers c ON lh.CustomerID = c.CustomerID
                WHERE lh.CustomerID = @customerId
                  AND lh.CreatedAt >= DATEADD(day, -@days, GETDATE())
                ORDER BY lh.CreatedAt DESC
            ";

            return (await connection.QueryAsync<LearningHistory>(sql, new { customerId, days })).ToList();
        }

        /// <summary>
        /// Lấy ngày học gần nhất
        /// </summary>
        public async Task<DateTime?> GetLastStudyDateAsync(int customerId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT MAX(CreatedAt)
                FROM LearningHistory
                WHERE CustomerID = @customerId
            ";

            return await connection.ExecuteScalarAsync<DateTime?>(sql, new { customerId });
        }
    }
}
