using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu từ vựng
    /// </summary>
    public class VocabularyRepository : IVocabularyRepository
    {
        private readonly string _connectionString;

        public VocabularyRepository(string connectionString)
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
        public async Task<PagedResult<Vocabulary>> ListAsync(PaginationSearchInput input)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@searchValue", input.SearchValue);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM Vocabularies v
                JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                WHERE (@searchValue = ''
                       OR v.Word LIKE '%' + @searchValue + '%'
                       OR v.Meaning LIKE '%' + @searchValue + '%'
                       OR v.Definition LIKE '%' + @searchValue + '%')
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT v.*, vc.CategoryName
                    FROM Vocabularies v
                    JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                    WHERE (@searchValue = ''
                           OR v.Word LIKE '%' + @searchValue + '%'
                           OR v.Meaning LIKE '%' + @searchValue + '%'
                           OR v.Definition LIKE '%' + @searchValue + '%')
                    ORDER BY v.Word
                ";
            }
            else
            {
                sqlData = @"
                    SELECT v.*, vc.CategoryName
                    FROM Vocabularies v
                    JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                    WHERE (@searchValue = ''
                           OR v.Word LIKE '%' + @searchValue + '%'
                           OR v.Meaning LIKE '%' + @searchValue + '%'
                           OR v.Definition LIKE '%' + @searchValue + '%')
                    ORDER BY v.Word
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<Vocabulary>(sqlData, parameters);

            return new PagedResult<Vocabulary>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Lấy thông tin 1 từ vựng
        /// </summary>
        public async Task<Vocabulary?> GetAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT v.*, vc.CategoryName
                FROM Vocabularies v
                JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                WHERE VocabularyID = @id
            ";

            return await connection.QueryFirstOrDefaultAsync<Vocabulary>(sql, new { id });
        }

        /// <summary>
        /// Thêm từ vựng
        /// </summary>
        public async Task<int> AddAsync(Vocabulary data)
        {
            using var connection = OpenConnection();

            string sql = @"
                INSERT INTO Vocabularies
                (Word, Definition, Meaning, Pronunciation, PartOfSpeech,
                 ExampleSentence, ExampleTranslation, CategoryID, DifficultyLevel,
                 ImageURL, AudioURL, IsActive, CreatedAt, UpdatedAt)
                VALUES
                (@Word, @Definition, @Meaning, @Pronunciation, @PartOfSpeech,
                 @ExampleSentence, @ExampleTranslation, @CategoryID, @DifficultyLevel,
                 @ImageURL, @AudioURL, @IsActive, GETDATE(), GETDATE());

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật từ vựng
        /// </summary>
        public async Task<bool> UpdateAsync(Vocabulary data)
        {
            using var connection = OpenConnection();

            string sql = @"
                UPDATE Vocabularies
                SET Word = @Word,
                    Definition = @Definition,
                    Meaning = @Meaning,
                    Pronunciation = @Pronunciation,
                    PartOfSpeech = @PartOfSpeech,
                    ExampleSentence = @ExampleSentence,
                    ExampleTranslation = @ExampleTranslation,
                    CategoryID = @CategoryID,
                    DifficultyLevel = @DifficultyLevel,
                    ImageURL = @ImageURL,
                    AudioURL = @AudioURL,
                    IsActive = @IsActive,
                    UpdatedAt = GETDATE()
                WHERE VocabularyID = @VocabularyID
            ";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa từ vựng
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                DELETE FROM Vocabularies
                WHERE VocabularyID = @id
            ";

            int rows = await connection.ExecuteAsync(sql, new { id });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra từ vựng có dữ liệu liên quan không
        /// </summary>
        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*) FROM Flashcards WHERE VocabularyID = @id
                UNION ALL
                SELECT COUNT(*) FROM Quizzes WHERE VocabularyID = @id
                UNION ALL
                SELECT COUNT(*) FROM LearningProgress WHERE VocabularyID = @id
            ";

            var counts = await connection.QueryAsync<int>(sql, new { id });
            return counts.Sum() > 0;
        }

        /// <summary>
        /// Danh sách từ vựng theo chủ đề
        /// </summary>
        public async Task<PagedResult<Vocabulary>> ListByCategoryAsync(PaginationSearchInput input, int categoryId)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@searchValue", input.SearchValue);
            parameters.Add("@categoryId", categoryId);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM Vocabularies
                WHERE CategoryID = @categoryId
                  AND (@searchValue = ''
                       OR Word LIKE '%' + @searchValue + '%'
                       OR Meaning LIKE '%' + @searchValue + '%')
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT v.*, vc.CategoryName
                    FROM Vocabularies v
                    JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                    WHERE v.CategoryID = @categoryId
                      AND (@searchValue = ''
                           OR v.Word LIKE '%' + @searchValue + '%'
                           OR v.Meaning LIKE '%' + @searchValue + '%')
                    ORDER BY v.Word
                ";
            }
            else
            {
                sqlData = @"
                    SELECT v.*, vc.CategoryName
                    FROM Vocabularies v
                    JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                    WHERE v.CategoryID = @categoryId
                      AND (@searchValue = ''
                           OR v.Word LIKE '%' + @searchValue + '%'
                           OR v.Meaning LIKE '%' + @searchValue + '%')
                    ORDER BY v.Word
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<Vocabulary>(sqlData, parameters);

            return new PagedResult<Vocabulary>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Danh sách từ vựng theo mức độ khó
        /// </summary>
        public async Task<PagedResult<Vocabulary>> ListByDifficultyAsync(PaginationSearchInput input, int difficultyLevel)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@searchValue", input.SearchValue);
            parameters.Add("@difficultyLevel", difficultyLevel);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM Vocabularies
                WHERE DifficultyLevel = @difficultyLevel
                  AND (@searchValue = ''
                       OR Word LIKE '%' + @searchValue + '%'
                       OR Meaning LIKE '%' + @searchValue + '%')
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT v.*, vc.CategoryName
                    FROM Vocabularies v
                    JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                    WHERE v.DifficultyLevel = @difficultyLevel
                      AND (@searchValue = ''
                           OR v.Word LIKE '%' + @searchValue + '%'
                           OR v.Meaning LIKE '%' + @searchValue + '%')
                    ORDER BY v.Word
                ";
            }
            else
            {
                sqlData = @"
                    SELECT v.*, vc.CategoryName
                    FROM Vocabularies v
                    JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                    WHERE v.DifficultyLevel = @difficultyLevel
                      AND (@searchValue = ''
                           OR v.Word LIKE '%' + @searchValue + '%'
                           OR v.Meaning LIKE '%' + @searchValue + '%')
                    ORDER BY v.Word
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<Vocabulary>(sqlData, parameters);

            return new PagedResult<Vocabulary>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Lấy danh sách từ vựng ngẫu nhiên
        /// </summary>
        public async Task<List<Vocabulary>> GetRandomAsync(int count, int categoryId = 0)
        {
            using var connection = OpenConnection();

            string sql;
            if (categoryId > 0)
            {
                sql = @"
                    SELECT TOP (@count) v.*, vc.CategoryName
                    FROM Vocabularies v
                    JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                    WHERE v.CategoryID = @categoryId AND v.IsActive = 1
                    ORDER BY NEWID()
                ";
            }
            else
            {
                sql = @"
                    SELECT TOP (@count) v.*, vc.CategoryName
                    FROM Vocabularies v
                    JOIN VocabularyCategories vc ON v.CategoryID = vc.CategoryID
                    WHERE v.IsActive = 1
                    ORDER BY NEWID()
                ";
            }

            return (await connection.QueryAsync<Vocabulary>(sql, new { count, categoryId })).ToList();
        }

        /// <summary>
        /// Đếm số từ vựng trong chủ đề
        /// </summary>
        public async Task<int> CountByCategoryAsync(int categoryId)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*)
                FROM Vocabularies
                WHERE CategoryID = @categoryId
            ";

            return await connection.ExecuteScalarAsync<int>(sql, new { categoryId });
        }
    }
}
