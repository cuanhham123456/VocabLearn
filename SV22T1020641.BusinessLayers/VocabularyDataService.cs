using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.DataLayers.SQLServer;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu từ vựng và chủ đề
    /// </summary>
    public static class VocabularyDataService
    {
        private static readonly IVocabularyCategoryRepository categoryDB;
        private static readonly IVocabularyRepository vocabularyDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static VocabularyDataService()
        {
            categoryDB = new VocabularyCategoryRepository(Configuration.ConnectionString);
            vocabularyDB = new VocabularyRepository(Configuration.ConnectionString);
        }

        #region VocabularyCategory

        /// <summary>
        /// Tìm kiếm và lấy danh sách chủ đề dưới dạng phân trang.
        /// </summary>
        public static async Task<PagedResult<VocabularyCategory>> ListCategoriesAsync(PaginationSearchInput input)
        {
            return await categoryDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy danh sách chủ đề đang hoạt động.
        /// </summary>
        public static async Task<List<VocabularyCategory>> GetActiveCategoriesAsync()
        {
            return await categoryDB.GetActiveCategoriesAsync();
        }

        /// <summary>
        /// Lấy thông tin một chủ đề.
        /// </summary>
        public static async Task<VocabularyCategory?> GetCategoryAsync(int categoryID)
        {
            return await categoryDB.GetAsync(categoryID);
        }

        /// <summary>
        /// Bổ sung chủ đề mới.
        /// </summary>
        public static async Task<int> AddCategoryAsync(VocabularyCategory data)
        {
            return await categoryDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật chủ đề.
        /// </summary>
        public static async Task<bool> UpdateCategoryAsync(VocabularyCategory data)
        {
            return await categoryDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa chủ đề.
        /// </summary>
        public static async Task<bool> DeleteCategoryAsync(int categoryID)
        {
            return await categoryDB.DeleteAsync(categoryID);
        }

        /// <summary>
        /// Kiểm tra chủ đề có dữ liệu liên quan.
        /// </summary>
        public static async Task<bool> IsCategoryUsedAsync(int categoryID)
        {
            return await categoryDB.IsUsedAsync(categoryID);
        }

        #endregion

        #region Vocabulary

        /// <summary>
        /// Tìm kiếm và lấy danh sách từ vựng dưới dạng phân trang.
        /// </summary>
        public static async Task<PagedResult<Vocabulary>> ListVocabulariesAsync(PaginationSearchInput input)
        {
            return await vocabularyDB.ListAsync(input);
        }

        /// <summary>
        /// Tìm kiếm từ vựng theo chủ đề.
        /// </summary>
        public static async Task<PagedResult<Vocabulary>> ListVocabulariesByCategoryAsync(PaginationSearchInput input, int categoryID)
        {
            return await vocabularyDB.ListByCategoryAsync(input, categoryID);
        }

        /// <summary>
        /// Tìm kiếm từ vựng theo mức độ khó.
        /// </summary>
        public static async Task<PagedResult<Vocabulary>> ListVocabulariesByDifficultyAsync(PaginationSearchInput input, int difficultyLevel)
        {
            return await vocabularyDB.ListByDifficultyAsync(input, difficultyLevel);
        }

        /// <summary>
        /// Lấy thông tin một từ vựng.
        /// </summary>
        public static async Task<Vocabulary?> GetVocabularyAsync(int vocabularyID)
        {
            return await vocabularyDB.GetAsync(vocabularyID);
        }

        /// <summary>
        /// Bổ sung từ vựng mới.
        /// </summary>
        public static async Task<int> AddVocabularyAsync(Vocabulary data)
        {
            return await vocabularyDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật từ vựng.
        /// </summary>
        public static async Task<bool> UpdateVocabularyAsync(Vocabulary data)
        {
            return await vocabularyDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa từ vựng.
        /// </summary>
        public static async Task<bool> DeleteVocabularyAsync(int vocabularyID)
        {
            return await vocabularyDB.DeleteAsync(vocabularyID);
        }

        /// <summary>
        /// Kiểm tra từ vựng có dữ liệu liên quan.
        /// </summary>
        public static async Task<bool> IsVocabularyUsedAsync(int vocabularyID)
        {
            return await vocabularyDB.IsUsedAsync(vocabularyID);
        }

        /// <summary>
        /// Lấy danh sách từ vựng ngẫu nhiên.
        /// </summary>
        public static async Task<List<Vocabulary>> GetRandomVocabulariesAsync(int count, int categoryID = 0)
        {
            return await vocabularyDB.GetRandomAsync(count, categoryID);
        }

        /// <summary>
        /// Đếm số từ vựng trong chủ đề.
        /// </summary>
        public static async Task<int> CountVocabulariesByCategoryAsync(int categoryID)
        {
            return await vocabularyDB.CountByCategoryAsync(categoryID);
        }

        #endregion
    }
}
