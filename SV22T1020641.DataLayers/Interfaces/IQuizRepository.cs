using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên Quiz
    /// </summary>
    public interface IQuizRepository : IGenericRepository<Quiz>
    {
        /// <summary>
        /// Lấy danh sách câu hỏi theo chủ đề
        /// </summary>
        /// <param name="categoryId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        Task<List<Quiz>> GetByCategoryAsync(int categoryId, int count = 0);

        /// <summary>
        /// Lấy danh sách câu hỏi ngẫu nhiên
        /// </summary>
        /// <param name="count"></param>
        /// <param name="difficultyLevel"></param>
        /// <returns></returns>
        Task<List<Quiz>> GetRandomAsync(int count, int difficultyLevel = 0);

        /// <summary>
        /// Lấy câu hỏi kèm đáp án
        /// </summary>
        /// <param name="quizId"></param>
        /// <returns></returns>
        Task<Quiz?> GetWithOptionsAsync(int quizId);
    }
}
