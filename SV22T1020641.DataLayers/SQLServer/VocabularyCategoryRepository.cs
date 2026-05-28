using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;
using System.Data;

namespace SV22T1020641.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu chủ đề từ vựng
    /// </summary>
    public class VocabularyCategoryRepository : IVocabularyCategoryRepository
    {
        private readonly string _connectionString;

        public VocabularyCategoryRepository(string connectionString)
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
        public async Task<PagedResult<VocabularyCategory>> ListAsync(PaginationSearchInput input)
        {
            using var connection = OpenConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@searchValue", input.SearchValue);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@pageSize", input.PageSize);

            string sqlCount = @"
                SELECT COUNT(*)
                FROM VocabularyCategories
                WHERE (@searchValue = ''
                       OR CategoryName LIKE '%' + @searchValue + '%'
                       OR Description LIKE '%' + @searchValue + '%')
            ";

            int rowCount = await connection.ExecuteScalarAsync<int>(sqlCount, parameters);

            string sqlData;

            if (input.PageSize == 0)
            {
                sqlData = @"
                    SELECT vc.*, 
                        (SELECT COUNT(*) FROM Vocabularies v WHERE v.CategoryID = vc.CategoryID) AS WordCount
                    FROM VocabularyCategories vc
                    WHERE (@searchValue = ''
                           OR CategoryName LIKE '%' + @searchValue + '%'
                           OR Description LIKE '%' + @searchValue + '%')
                    ORDER BY DisplayOrder, CategoryName
                ";
            }
            else
            {
                sqlData = @"
                    SELECT vc.*, 
                        (SELECT COUNT(*) FROM Vocabularies v WHERE v.CategoryID = vc.CategoryID) AS WordCount
                    FROM VocabularyCategories vc
                    WHERE (@searchValue = ''
                           OR CategoryName LIKE '%' + @searchValue + '%'
                           OR Description LIKE '%' + @searchValue + '%')
                    ORDER BY DisplayOrder, CategoryName
                    OFFSET @offset ROWS
                    FETCH NEXT @pageSize ROWS ONLY
                ";
            }

            var data = await connection.QueryAsync<VocabularyCategory>(sqlData, parameters);

            return new PagedResult<VocabularyCategory>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        /// <summary>
        /// Lấy thông tin 1 chủ đề
        /// </summary>
        public async Task<VocabularyCategory?> GetAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT vc.*, 
                    (SELECT COUNT(*) FROM Vocabularies v WHERE v.CategoryID = vc.CategoryID) AS WordCount
                FROM VocabularyCategories vc
                WHERE CategoryID = @id
            ";

            return await connection.QueryFirstOrDefaultAsync<VocabularyCategory>(sql, new { id });
        }

        /// <summary>
        /// Thêm chủ đề
        /// </summary>
        public async Task<int> AddAsync(VocabularyCategory data)
        {
            using var connection = OpenConnection();

            string sql = @"
                INSERT INTO VocabularyCategories
                (CategoryName, Description, Icon, DisplayOrder, IsActive)
                VALUES
                (@CategoryName, @Description, @Icon, @DisplayOrder, @IsActive);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật chủ đề
        /// </summary>
        public async Task<bool> UpdateAsync(VocabularyCategory data)
        {
            using var connection = OpenConnection();

            string sql = @"
                UPDATE VocabularyCategories
                SET CategoryName = @CategoryName,
                    Description = @Description,
                    Icon = @Icon,
                    DisplayOrder = @DisplayOrder,
                    IsActive = @IsActive
                WHERE CategoryID = @CategoryID
            ";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa chủ đề
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                DELETE FROM VocabularyCategories
                WHERE CategoryID = @id
            ";

            int rows = await connection.ExecuteAsync(sql, new { id });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra chủ đề có từ vựng không
        /// </summary>
        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT COUNT(*)
                FROM Vocabularies
                WHERE CategoryID = @id
            ";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { id });
            return count > 0;
        }

        /// <summary>
        /// Lấy danh sách chủ đề đang hoạt động
        /// </summary>
        public async Task<List<VocabularyCategory>> GetActiveCategoriesAsync()
        {
            using var connection = OpenConnection();

            string sql = @"
                SELECT vc.*, 
                    (SELECT COUNT(*) FROM Vocabularies v WHERE v.CategoryID = vc.CategoryID) AS WordCount
                FROM VocabularyCategories vc
                WHERE IsActive = 1
                ORDER BY DisplayOrder, CategoryName
            ";

            return (await connection.QueryAsync<VocabularyCategory>(sql)).ToList();
        }
    }
}
