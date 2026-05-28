using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu Quiz
    /// </summary>
    public class QuizRepository : IQuizRepository
    {
        private readonly string _connectionString;

        public QuizRepository(string connectionString)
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
        public async Task<PagedResult<Quiz>> ListAsync(PaginationSearchInput input)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@searchValue", input.SearchValue);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM Quizzes q
                LEFT JOIN VocabularyCategories vc ON q.CategoryID = vc.CategoryID
                WHERE (@searchValue = ''
                       OR q.QuestionText LIKE '%' + @searchValue + '%'
                       OR vc.CategoryName LIKE '%' + @searchValue + '%')
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT q.*, vc.CategoryName, v.Word
                    FROM Quizzes q
                    LEFT JOIN VocabularyCategories vc ON q.CategoryID = vc.CategoryID
                    LEFT JOIN Vocabularies v ON q.VocabularyID = v.VocabularyID
                    WHERE (@searchValue = ''
                           OR q.QuestionText LIKE '%' + @searchValue + '%'
                           OR vc.CategoryName LIKE '%' + @searchValue + '%')
                    ORDER BY q.QuizID DESC
                ";
            }
            else
            {
                sqlData = @"
                    SELECT q.*, vc.CategoryName, v.Word
                    FROM Quizzes q
                    LEFT JOIN VocabularyCategories vc ON q.CategoryID = vc.CategoryID
                    LEFT JOIN Vocabularies v ON q.VocabularyID = v.VocabularyID
                    WHERE (@searchValue = ''
                           OR q.QuestionText LIKE '%' + @searchValue + '%'
                           OR vc.CategoryName LIKE '%' + @searchValue + '%')
                    ORDER BY q.QuizID DESC
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<Quiz>(sqlData, parameters);

            return new PagedResult<Quiz>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Lấy thông tin 1 câu hỏi
        /// </summary>
        public async Task<Quiz?> GetAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT q.*, vc.CategoryName, v.Word
                FROM Quizzes q
                LEFT JOIN VocabularyCategories vc ON q.CategoryID = vc.CategoryID
                LEFT JOIN Vocabularies v ON q.VocabularyID = v.VocabularyID
                WHERE q.QuizID = @id
            ";

            return await connection.QueryFirstOrDefaultAsync<Quiz>(sql, new { id });
        }

        /// <summary>
        /// Thêm câu hỏi
        /// </summary>
        public async Task<int> AddAsync(Quiz data)
        {
            using var connection = OpenConnection();

            string sql = @"
                INSERT INTO Quizzes
                (QuestionText, QuestionType, CategoryID, VocabularyID, DifficultyLevel, Explanation, IsActive, CreatedAt)
                VALUES
                (@QuestionText, @QuestionType, @CategoryID, @VocabularyID, @DifficultyLevel, @Explanation, @IsActive, GETDATE());

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật câu hỏi
        /// </summary>
        public async Task<bool> UpdateAsync(Quiz data)
        {
            using var connection = OpenConnection();

            string sql = @"
                UPDATE Quizzes
                SET QuestionText = @QuestionText,
                    QuestionType = @QuestionType,
                    CategoryID = @CategoryID,
                    VocabularyID = @VocabularyID,
                    DifficultyLevel = @DifficultyLevel,
                    Explanation = @Explanation,
                    IsActive = @IsActive
                WHERE QuizID = @QuizID
            ";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa câu hỏi
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = OpenConnection();

            // Xóa đáp án trước
            string deleteOptions = @"DELETE FROM QuizOptions WHERE QuizID = @id";
            await connection.ExecuteAsync(deleteOptions, new { id });

            string sql = @"
                DELETE FROM Quizzes
                WHERE QuizID = @id
            ";

            int rows = await connection.ExecuteAsync(sql, new { id });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra câu hỏi có dữ liệu liên quan
        /// </summary>
        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*)
                FROM QuizResults
                WHERE QuizID = @id
            ";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { id });
            return count > 0;
        }

        /// <summary>
        /// Lấy câu hỏi theo chủ đề
        /// </summary>
        public async Task<List<Quiz>> GetByCategoryAsync(int categoryId, int count = 0)
        {
            using var connection = OpenConnection();

            string sql;
            if (count > 0)
            {
                sql = @"
                    SELECT TOP (@count) q.*, vc.CategoryName, v.Word
                    FROM Quizzes q
                    LEFT JOIN VocabularyCategories vc ON q.CategoryID = vc.CategoryID
                    LEFT JOIN Vocabularies v ON q.VocabularyID = v.VocabularyID
                    WHERE q.CategoryID = @categoryId AND q.IsActive = 1
                    ORDER BY NEWID()
                ";
            }
            else
            {
                sql = @"
                    SELECT q.*, vc.CategoryName, v.Word
                    FROM Quizzes q
                    LEFT JOIN VocabularyCategories vc ON q.CategoryID = vc.CategoryID
                    LEFT JOIN Vocabularies v ON q.VocabularyID = v.VocabularyID
                    WHERE q.CategoryID = @categoryId AND q.IsActive = 1
                    ORDER BY q.QuizID
                ";
            }

            return (await connection.QueryAsync<Quiz>(sql, new { categoryId, count })).ToList();
        }

        /// <summary>
        /// Lấy câu hỏi ngẫu nhiên
        /// </summary>
        public async Task<List<Quiz>> GetRandomAsync(int count, int difficultyLevel = 0)
        {
            using var connection = OpenConnection();

            string sql;
            if (difficultyLevel > 0)
            {
                sql = @"
                    SELECT TOP (@count) q.*, vc.CategoryName, v.Word
                    FROM Quizzes q
                    LEFT JOIN VocabularyCategories vc ON q.CategoryID = vc.CategoryID
                    LEFT JOIN Vocabularies v ON q.VocabularyID = v.VocabularyID
                    WHERE q.DifficultyLevel = @difficultyLevel AND q.IsActive = 1
                    ORDER BY NEWID()
                ";
            }
            else
            {
                sql = @"
                    SELECT TOP (@count) q.*, vc.CategoryName, v.Word
                    FROM Quizzes q
                    LEFT JOIN VocabularyCategories vc ON q.CategoryID = vc.CategoryID
                    LEFT JOIN Vocabularies v ON q.VocabularyID = v.VocabularyID
                    WHERE q.IsActive = 1
                    ORDER BY NEWID()
                ";
            }

            return (await connection.QueryAsync<Quiz>(sql, new { count, difficultyLevel })).ToList();
        }

        /// <summary>
        /// Lấy câu hỏi kèm đáp án
        /// </summary>
        public async Task<Quiz?> GetWithOptionsAsync(int quizId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT q.*, vc.CategoryName, v.Word
                FROM Quizzes q
                LEFT JOIN VocabularyCategories vc ON q.CategoryID = vc.CategoryID
                LEFT JOIN Vocabularies v ON q.VocabularyID = v.VocabularyID
                WHERE q.QuizID = @quizId
            ";

            var quiz = await connection.QueryFirstOrDefaultAsync<Quiz>(sql, new { quizId });

            if (quiz != null)
            {
                string optionsSql = @"
                    SELECT * FROM QuizOptions
                    WHERE QuizID = @quizId
                    ORDER BY DisplayOrder
                ";
                quiz.Options = (await connection.QueryAsync<QuizOption>(optionsSql, new { quizId })).ToList();
            }

            return quiz;
        }
    }
}
