using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Vocabulary;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu đáp án Quiz
    /// </summary>
    public class QuizOptionRepository : IQuizOptionRepository
    {
        private readonly string _connectionString;

        public QuizOptionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Lấy danh sách đáp án theo câu hỏi
        /// </summary>
        public async Task<List<QuizOption>> GetByQuizAsync(int quizId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT *
                FROM QuizOptions
                WHERE QuizID = @quizId
                ORDER BY DisplayOrder
            ";

            return (await connection.QueryAsync<QuizOption>(sql, new { quizId })).ToList();
        }

        /// <summary>
        /// Thêm đáp án
        /// </summary>
        public async Task<int> AddAsync(QuizOption option)
        {
            using var connection = OpenConnection();

            string sql = @"
                INSERT INTO QuizOptions
                (QuizID, OptionText, IsCorrect, DisplayOrder)
                VALUES
                (@QuizID, @OptionText, @IsCorrect, @DisplayOrder);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            return await connection.ExecuteScalarAsync<int>(sql, option);
        }

        /// <summary>
        /// Cập nhật đáp án
        /// </summary>
        public async Task<bool> UpdateAsync(QuizOption option)
        {
            using var connection = OpenConnection();

            string sql = @"
                UPDATE QuizOptions
                SET OptionText = @OptionText,
                    IsCorrect = @IsCorrect,
                    DisplayOrder = @DisplayOrder
                WHERE OptionID = @OptionID
            ";

            int rows = await connection.ExecuteAsync(sql, option);
            return rows > 0;
        }

        /// <summary>
        /// Xóa đáp án
        /// </summary>
        public async Task<bool> DeleteAsync(int optionId)
        {
            using var connection = OpenConnection();

            string sql = @"
                DELETE FROM QuizOptions
                WHERE OptionID = @optionId
            ";

            int rows = await connection.ExecuteAsync(sql, new { optionId });
            return rows > 0;
        }

        /// <summary>
        /// Xóa tất cả đáp án của câu hỏi
        /// </summary>
        public async Task<bool> DeleteByQuizAsync(int quizId)
        {
            using var connection = OpenConnection();

            string sql = @"
                DELETE FROM QuizOptions
                WHERE QuizID = @quizId
            ";

            int rows = await connection.ExecuteAsync(sql, new { quizId });
            return rows > 0;
        }

        /// <summary>
        /// Lấy đáp án đúng
        /// </summary>
        public async Task<QuizOption?> GetCorrectOptionAsync(int quizId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT *
                FROM QuizOptions
                WHERE QuizID = @quizId AND IsCorrect = 1
            ";

            return await connection.QueryFirstOrDefaultAsync<QuizOption>(sql, new { quizId });
        }
    }
}
