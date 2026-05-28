using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu Flashcard
    /// </summary>
    public class FlashcardRepository : IFlashcardRepository
    {
        private readonly string _connectionString;

        public FlashcardRepository(string connectionString)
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
        public async Task<PagedResult<Flashcard>> ListAsync(PaginationSearchInput input)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@searchValue", input.SearchValue);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM Flashcards f
                JOIN Vocabularies v ON f.VocabularyID = v.VocabularyID
                WHERE (@searchValue = ''
                       OR f.FrontContent LIKE '%' + @searchValue + '%'
                       OR f.BackContent LIKE '%' + @searchValue + '%'
                       OR v.Word LIKE '%' + @searchValue + '%')
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT f.*, v.Word
                    FROM Flashcards f
                    JOIN Vocabularies v ON f.VocabularyID = v.VocabularyID
                    WHERE (@searchValue = ''
                           OR f.FrontContent LIKE '%' + @searchValue + '%'
                           OR f.BackContent LIKE '%' + @searchValue + '%'
                           OR v.Word LIKE '%' + @searchValue + '%')
                    ORDER BY f.FlashcardID DESC
                ";
            }
            else
            {
                sqlData = @"
                    SELECT f.*, v.Word
                    FROM Flashcards f
                    JOIN Vocabularies v ON f.VocabularyID = v.VocabularyID
                    WHERE (@searchValue = ''
                           OR f.FrontContent LIKE '%' + @searchValue + '%'
                           OR f.BackContent LIKE '%' + @searchValue + '%'
                           OR v.Word LIKE '%' + @searchValue + '%')
                    ORDER BY f.FlashcardID DESC
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<Flashcard>(sqlData, parameters);

            return new PagedResult<Flashcard>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Lấy thông tin 1 flashcard
        /// </summary>
        public async Task<Flashcard?> GetAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT f.*, v.Word
                FROM Flashcards f
                JOIN Vocabularies v ON f.VocabularyID = v.VocabularyID
                WHERE FlashcardID = @id
            ";

            return await connection.QueryFirstOrDefaultAsync<Flashcard>(sql, new { id });
        }

        /// <summary>
        /// Thêm flashcard
        /// </summary>
        public async Task<int> AddAsync(Flashcard data)
        {
            using var connection = OpenConnection();

            string sql = @"
                INSERT INTO Flashcards
                (VocabularyID, FrontContent, BackContent, Notes, IsActive, CreatedAt)
                VALUES
                (@VocabularyID, @FrontContent, @BackContent, @Notes, @IsActive, GETDATE());

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật flashcard
        /// </summary>
        public async Task<bool> UpdateAsync(Flashcard data)
        {
            using var connection = OpenConnection();

            string sql = @"
                UPDATE Flashcards
                SET VocabularyID = @VocabularyID,
                    FrontContent = @FrontContent,
                    BackContent = @BackContent,
                    Notes = @Notes,
                    IsActive = @IsActive
                WHERE FlashcardID = @FlashcardID
            ";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa flashcard
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                DELETE FROM Flashcards
                WHERE FlashcardID = @id
            ";

            int rows = await connection.ExecuteAsync(sql, new { id });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra flashcard có dữ liệu liên quan
        /// </summary>
        public async Task<bool> IsUsedAsync(int id)
        {
            return false;
        }

        /// <summary>
        /// Lấy flashcard theo chủ đề
        /// </summary>
        public async Task<List<Flashcard>> GetByCategoryAsync(int categoryId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT f.*, v.Word
                FROM Flashcards f
                JOIN Vocabularies v ON f.VocabularyID = v.VocabularyID
                WHERE v.CategoryID = @categoryId AND f.IsActive = 1
                ORDER BY f.FlashcardID
            ";

            return (await connection.QueryAsync<Flashcard>(sql, new { categoryId })).ToList();
        }

        /// <summary>
        /// Lấy flashcard ngẫu nhiên
        /// </summary>
        public async Task<List<Flashcard>> GetRandomAsync(int count, int categoryId = 0)
        {
            using var connection = OpenConnection();

            string sql;
            if (categoryId > 0)
            {
                sql = @"
                    SELECT TOP (@count) f.*, v.Word
                    FROM Flashcards f
                    JOIN Vocabularies v ON f.VocabularyID = v.VocabularyID
                    WHERE v.CategoryID = @categoryId AND f.IsActive = 1
                    ORDER BY NEWID()
                ";
            }
            else
            {
                sql = @"
                    SELECT TOP (@count) f.*, v.Word
                    FROM Flashcards f
                    JOIN Vocabularies v ON f.VocabularyID = v.VocabularyID
                    WHERE f.IsActive = 1
                    ORDER BY NEWID()
                ";
            }

            return (await connection.QueryAsync<Flashcard>(sql, new { count, categoryId })).ToList();
        }

        /// <summary>
        /// Lấy flashcard theo từ vựng
        /// </summary>
        public async Task<Flashcard?> GetByVocabularyAsync(int vocabularyId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT f.*, v.Word
                FROM Flashcards f
                JOIN Vocabularies v ON f.VocabularyID = v.VocabularyID
                WHERE f.VocabularyID = @vocabularyId
            ";

            return await connection.QueryFirstOrDefaultAsync<Flashcard>(sql, new { vocabularyId });
        }
    }
}
