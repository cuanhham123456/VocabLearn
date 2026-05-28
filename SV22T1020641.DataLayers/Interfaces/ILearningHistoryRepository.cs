using SV22T1020641.Models.Common;
using SV22T1020641.Models.Learning;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên LearningHistory
    /// </summary>
    public interface ILearningHistoryRepository
    {
        /// <summary>
        /// Thêm lịch sử học tập
        /// </summary>
        /// <param name="history"></param>
        /// <returns></returns>
        Task<int> AddAsync(LearningHistory history);

        /// <summary>
        /// Lấy lịch sử học tập của ngưới học
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResult<LearningHistory>> ListByCustomerAsync(int customerId, PaginationSearchInput input);

        /// <summary>
        /// Lấy lịch sử học tập gần đây
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="days"></param>
        /// <returns></returns>
        Task<List<LearningHistory>> GetRecentAsync(int customerId, int days = 7);

        /// <summary>
        /// Lấy ngày học gần nhất
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<DateTime?> GetLastStudyDateAsync(int customerId);
    }
}
