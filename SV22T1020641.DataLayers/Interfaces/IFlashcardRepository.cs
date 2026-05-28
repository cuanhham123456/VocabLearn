using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên Flashcard
    /// </summary>
    public interface IFlashcardRepository : IGenericRepository<Flashcard>
    {
        /// <summary>
        /// Lấy danh sách flashcard theo chủ đề
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        Task<List<Flashcard>> GetByCategoryAsync(int categoryId);

        /// <summary>
        /// Lấy danh sách flashcard ngẫu nhiên
        /// </summary>
        /// <param name="count"></param>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        Task<List<Flashcard>> GetRandomAsync(int count, int categoryId = 0);

        /// <summary>
        /// Lấy flashcard theo từ vựng
        /// </summary>
        /// <param name="vocabularyId"></param>
        /// <returns></returns>
        Task<Flashcard?> GetByVocabularyAsync(int vocabularyId);
    }
}
