using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên QuizResult
    /// </summary>
    public interface IQuizResultRepository
    {
        /// <summary>
        /// Lưu kết quả làm quiz
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        Task<int> AddAsync(QuizResult result);

        /// <summary>
        /// Lấy lịch sử làm quiz của ngưới học
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResult<QuizResult>> GetHistoryAsync(int customerId, PaginationSearchInput input);

        /// <summary>
        /// Đếm số câu đúng của ngưới học
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<int> CountCorrectAsync(int customerId);

        /// <summary>
        /// Đếm số câu sai của ngưới học
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<int> CountWrongAsync(int customerId);

        /// <summary>
        /// Lấy kết quả theo chủ đề
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        Task<List<QuizResult>> GetByCategoryAsync(int customerId, int categoryId);
    }
}
