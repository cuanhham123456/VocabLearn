using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu kết quả Quiz
    /// </summary>
    public class QuizResultRepository : IQuizResultRepository
    {
        private readonly string _connectionString;

        public QuizResultRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Lưu kết quả làm quiz
        /// </summary>
        public async Task<int> AddAsync(QuizResult result)
        {
            using var connection = OpenConnection();

            string sql = @"
                INSERT INTO QuizResults
                (CustomerID, QuizID, SelectedOptionID, IsCorrect, TimeTaken, CompletedAt)
                VALUES
                (@CustomerID, @QuizID, @SelectedOptionID, @IsCorrect, @TimeTaken, GETDATE());

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            return await connection.ExecuteScalarAsync<int>(sql, result);
        }

        /// <summary>
        /// Lấy lịch sử làm quiz
        /// </summary>
        public async Task<PagedResult<QuizResult>> GetHistoryAsync(int customerId, PaginationSearchInput input)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@customerId", customerId);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM QuizResults
                WHERE CustomerID = @customerId
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT qr.*, q.QuestionText, c.FullName AS CustomerName
                    FROM QuizResults qr
                    JOIN Quizzes q ON qr.QuizID = q.QuizID
                    JOIN Customers c ON qr.CustomerID = c.CustomerID
                    WHERE qr.CustomerID = @customerId
                    ORDER BY qr.CompletedAt DESC
                ";
            }
            else
            {
                sqlData = @"
                    SELECT qr.*, q.QuestionText, c.FullName AS CustomerName
                    FROM QuizResults qr
                    JOIN Quizzes q ON qr.QuizID = q.QuizID
                    JOIN Customers c ON qr.CustomerID = c.CustomerID
                    WHERE qr.CustomerID = @customerId
                    ORDER BY qr.CompletedAt DESC
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<QuizResult>(sqlData, parameters);

            return new PagedResult<QuizResult>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Đếm số câu đúng
        /// </summary>
        public async Task<int> CountCorrectAsync(int customerId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*)
                FROM QuizResults
                WHERE CustomerID = @customerId AND IsCorrect = 1
            ";

            return await connection.ExecuteScalarAsync<int>(sql, new { customerId });
        }

        /// <summary>
        /// Đếm số câu sai
        /// </summary>
        public async Task<int> CountWrongAsync(int customerId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*)
                FROM QuizResults
                WHERE CustomerID = @customerId AND IsCorrect = 0
            ";

            return await connection.ExecuteScalarAsync<int>(sql, new { customerId });
        }

        /// <summary>
        /// Lấy kết quả theo chủ đề
        /// </summary>
        public async Task<List<QuizResult>> GetByCategoryAsync(int customerId, int categoryId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT qr.*, q.QuestionText, c.FullName AS CustomerName
                FROM QuizResults qr
                JOIN Quizzes q ON qr.QuizID = q.QuizID
                JOIN Customers c ON qr.CustomerID = c.CustomerID
                WHERE qr.CustomerID = @customerId AND q.CategoryID = @categoryId
                ORDER BY qr.CompletedAt DESC
            ";

            return (await connection.QueryAsync<QuizResult>(sql, new { customerId, categoryId })).ToList();
        }
    }
}
