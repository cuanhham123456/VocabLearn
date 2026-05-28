using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên Vocabulary
    /// </summary>
    public interface IVocabularyRepository : IGenericRepository<Vocabulary>
    {
        /// <summary>
        /// Tìm kiếm và lấy danh sách từ vựng theo chủ đề
        /// </summary>
        /// <param name="input"></param>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        Task<PagedResult<Vocabulary>> ListByCategoryAsync(PaginationSearchInput input, int categoryId);

        /// <summary>
        /// Tìm kiếm từ vựng theo mức độ khó
        /// </summary>
        /// <param name="input"></param>
        /// <param name="difficultyLevel"></param>
        /// <returns></returns>
        Task<PagedResult<Vocabulary>> ListByDifficultyAsync(PaginationSearchInput input, int difficultyLevel);

        /// <summary>
        /// Lấy danh sách từ vựng ngẫu nhiên cho Quiz
        /// </summary>
        /// <param name="count"></param>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        Task<List<Vocabulary>> GetRandomAsync(int count, int categoryId = 0);

        /// <summary>
        /// Đếm số từ vựng trong một chủ đề
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        Task<int> CountByCategoryAsync(int categoryId);
    }
}
