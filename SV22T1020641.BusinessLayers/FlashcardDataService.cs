using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.DataLayers.SQLServer;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu Flashcard
    /// </summary>
    public static class FlashcardDataService
    {
        private static readonly IFlashcardRepository flashcardDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static FlashcardDataService()
        {
            flashcardDB = new FlashcardRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Tìm kiếm và lấy danh sách flashcard dưới dạng phân trang.
        /// </summary>
        public static async Task<PagedResult<Flashcard>> ListFlashcardsAsync(PaginationSearchInput input)
        {
            return await flashcardDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin một flashcard.
        /// </summary>
        public static async Task<Flashcard?> GetFlashcardAsync(int flashcardID)
        {
            return await flashcardDB.GetAsync(flashcardID);
        }

        /// <summary>
        /// Bổ sung flashcard mới.
        /// </summary>
        public static async Task<int> AddFlashcardAsync(Flashcard data)
        {
            return await flashcardDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật flashcard.
        /// </summary>
        public static async Task<bool> UpdateFlashcardAsync(Flashcard data)
        {
            return await flashcardDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa flashcard.
        /// </summary>
        public static async Task<bool> DeleteFlashcardAsync(int flashcardID)
        {
            return await flashcardDB.DeleteAsync(flashcardID);
        }

        /// <summary>
        /// Lấy flashcard theo chủ đề.
        /// </summary>
        public static async Task<List<Flashcard>> GetFlashcardsByCategoryAsync(int categoryID)
        {
            return await flashcardDB.GetByCategoryAsync(categoryID);
        }

        /// <summary>
        /// Lấy danh sách flashcard ngẫu nhiên.
        /// </summary>
        public static async Task<List<Flashcard>> GetRandomFlashcardsAsync(int count, int categoryID = 0)
        {
            return await flashcardDB.GetRandomAsync(count, categoryID);
        }

        /// <summary>
        /// Lấy flashcard theo từ vựng.
        /// </summary>
        public static async Task<Flashcard?> GetFlashcardByVocabularyAsync(int vocabularyID)
        {
            return await flashcardDB.GetByVocabularyAsync(vocabularyID);
        }
    }
}
