using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Learning;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu tiến độ học tập
    /// </summary>
    public class LearningProgressRepository : ILearningProgressRepository
    {
        private readonly string _connectionString;

        public LearningProgressRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Lấy danh sách tiến độ của người học
        /// </summary>
        public async Task<PagedResult<LearningProgress>> ListByCustomerAsync(int customerId, PaginationSearchInput input)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@customerId", customerId);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM LearningProgress
                WHERE CustomerID = @customerId
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT lp.*, v.Word, v.Meaning, c.FullName AS CustomerName
                    FROM LearningProgress lp
                    JOIN Vocabularies v ON lp.VocabularyID = v.VocabularyID
                    JOIN Customers c ON lp.CustomerID = c.CustomerID
                    WHERE lp.CustomerID = @customerId
                    ORDER BY lp.LastReviewedAt DESC
                ";
            }
            else
            {
                sqlData = @"
                    SELECT lp.*, v.Word, v.Meaning, c.FullName AS CustomerName
                    FROM LearningProgress lp
                    JOIN Vocabularies v ON lp.VocabularyID = v.VocabularyID
                    JOIN Customers c ON lp.CustomerID = c.CustomerID
                    WHERE lp.CustomerID = @customerId
                    ORDER BY lp.LastReviewedAt DESC
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<LearningProgress>(sqlData, parameters);

            return new PagedResult<LearningProgress>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Lấy tiến độ của một từ vựng
        /// </summary>
        public async Task<LearningProgress?> GetAsync(int customerId, int vocabularyId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT lp.*, v.Word, v.Meaning, c.FullName AS CustomerName
                FROM LearningProgress lp
                JOIN Vocabularies v ON lp.VocabularyID = v.VocabularyID
                JOIN Customers c ON lp.CustomerID = c.CustomerID
                WHERE lp.CustomerID = @customerId AND lp.VocabularyID = @vocabularyId
            ";

            return await connection.QueryFirstOrDefaultAsync<LearningProgress>(sql, new { customerId, vocabularyId });
        }

        /// <summary>
        /// Thêm hoặc cập nhật tiến độ
        /// </summary>
        public async Task<bool> SaveAsync(LearningProgress progress)
        {
            using var connection = OpenConnection();

            // Kiểm tra đã tồn tại chưa
            string checkSql = @"
                SELECT COUNT(*)
                FROM LearningProgress
                WHERE CustomerID = @CustomerID AND VocabularyID = @VocabularyID
            ";

            int exists = await connection.ExecuteScalarAsync<int>(checkSql, progress);

            if (exists > 0)
            {
                // Cập nhật
                string sql = @"
                    UPDATE LearningProgress
                    SET DifficultyLevel = @DifficultyLevel,
                        ReviewCount = @ReviewCount,
                        CorrectCount = @CorrectCount,
                        WrongCount = @WrongCount,
                        LastReviewedAt = @LastReviewedAt,
                        NextReviewAt = @NextReviewAt,
                        IsMastered = @IsMastered,
                        UpdatedAt = GETDATE()
                    WHERE CustomerID = @CustomerID AND VocabularyID = @VocabularyID
                ";

                int rows = await connection.ExecuteAsync(sql, progress);
                return rows > 0;
            }
            else
            {
                // Thêm mới
                string sql = @"
                    INSERT INTO LearningProgress
                    (CustomerID, VocabularyID, DifficultyLevel, ReviewCount, CorrectCount,
                     WrongCount, LastReviewedAt, NextReviewAt, IsMastered, CreatedAt, UpdatedAt)
                    VALUES
                    (@CustomerID, @VocabularyID, @DifficultyLevel, @ReviewCount, @CorrectCount,
                     @WrongCount, @LastReviewedAt, @NextReviewAt, @IsMastered, GETDATE(), GETDATE())
                ";

                int rows = await connection.ExecuteAsync(sql, progress);
                return rows > 0;
            }
        }

        /// <summary>
        /// Đánh dấu mức độ khó
        /// If a progress row does not exist for the customer + vocabulary, insert one.
        /// </summary>
        public async Task<bool> SetDifficultyAsync(int customerId, int vocabularyId, int difficultyLevel)
        {
            using var connection = OpenConnection();

            // Try update first
            string updateSql = @"
                UPDATE LearningProgress
                SET DifficultyLevel = @difficultyLevel,
                    UpdatedAt = GETDATE()
                WHERE CustomerID = @customerId AND VocabularyID = @vocabularyId
            ";

            int rows = await connection.ExecuteAsync(updateSql, new { customerId, vocabularyId, difficultyLevel });

            if (rows > 0)
            {
                return true;
            }

            // If no existing record, insert a new progress row with sensible defaults
            string insertSql = @"
                INSERT INTO LearningProgress
                (CustomerID, VocabularyID, DifficultyLevel, ReviewCount, CorrectCount, WrongCount, LastReviewedAt, NextReviewAt, IsMastered, CreatedAt, UpdatedAt)
                VALUES
                (@customerId, @vocabularyId, @difficultyLevel, 0, 0, 0, NULL, NULL, 0, GETDATE(), GETDATE())
            ";

            try
            {
                int inserted = await connection.ExecuteAsync(insertSql, new { customerId, vocabularyId, difficultyLevel });
                return inserted > 0;
            }
            catch
            {
                // If insert failed (e.g., race condition causing unique constraint), attempt update again
                int finalRows = await connection.ExecuteAsync(updateSql, new { customerId, vocabularyId, difficultyLevel });
                return finalRows > 0;
            }
        }

        /// <summary>
        /// Đánh dấu đã thuộc
        /// </summary>
        public async Task<bool> SetMasteredAsync(int customerId, int vocabularyId, bool isMastered)
        {
            using var connection = OpenConnection();

            string sql = @"
                UPDATE LearningProgress
                SET IsMastered = @isMastered,
                    UpdatedAt = GETDATE()
                WHERE CustomerID = @customerId AND VocabularyID = @vocabularyId
            ";

            int rows = await connection.ExecuteAsync(sql, new { customerId, vocabularyId, isMastered });
            return rows > 0;
        }

        /// <summary>
        /// Lấy danh sách từ cần ôn tập
        /// </summary>
        public async Task<List<LearningProgress>> GetReviewListAsync(int customerId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT lp.*, v.Word, v.Meaning, c.FullName AS CustomerName
                FROM LearningProgress lp
                JOIN Vocabularies v ON lp.VocabularyID = v.VocabularyID
                JOIN Customers c ON lp.CustomerID = c.CustomerID
                WHERE lp.CustomerID = @customerId
                  AND (lp.NextReviewAt IS NULL OR lp.NextReviewAt <= DATEADD(day, 1, GETDATE()))
                  AND lp.IsMastered = 0
                ORDER BY lp.NextReviewAt
            ";

            return (await connection.QueryAsync<LearningProgress>(sql, new { customerId })).ToList();
        }

        /// <summary>
        /// Đếm số từ đã học
        /// </summary>
        public async Task<int> CountLearnedAsync(int customerId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*)
                FROM LearningProgress
                WHERE CustomerID = @customerId
            ";

            return await connection.ExecuteScalarAsync<int>(sql, new { customerId });
        }

        /// <summary>
        /// Đếm số từ đã thuộc
        /// </summary>
        public async Task<int> CountMasteredAsync(int customerId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*)
                FROM LearningProgress
                WHERE CustomerID = @customerId AND IsMastered = 1
            ";

            return await connection.ExecuteScalarAsync<int>(sql, new { customerId });
        }
    }
}
