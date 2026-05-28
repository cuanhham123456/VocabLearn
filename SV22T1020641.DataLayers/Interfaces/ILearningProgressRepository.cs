using SV22T1020641.Models.Common;
using SV22T1020641.Models.Learning;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên LearningProgress
    /// </summary>
    public interface ILearningProgressRepository
    {
        /// <summary>
        /// Lấy danh sách tiến độ học tập của ngưới học
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResult<LearningProgress>> ListByCustomerAsync(int customerId, PaginationSearchInput input);

        /// <summary>
        /// Lấy tiến độ học của một từ vựng cụ thể
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="vocabularyId"></param>
        /// <returns></returns>
        Task<LearningProgress?> GetAsync(int customerId, int vocabularyId);

        /// <summary>
        /// Thêm hoặc cập nhật tiến độ học tập
        /// </summary>
        /// <param name="progress"></param>
        /// <returns></returns>
        Task<bool> SaveAsync(LearningProgress progress);

        /// <summary>
        /// Đánh dấu mức độ khó cho từ vựng
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="vocabularyId"></param>
        /// <param name="difficultyLevel"></param>
        /// <returns></returns>
        Task<bool> SetDifficultyAsync(int customerId, int vocabularyId, int difficultyLevel);

        /// <summary>
        /// Đánh dấu đã thuộc từ vựng
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="vocabularyId"></param>
        /// <param name="isMastered"></param>
        /// <returns></returns>
        Task<bool> SetMasteredAsync(int customerId, int vocabularyId, bool isMastered);

        /// <summary>
        /// Lấy danh sách từ cần ôn tập
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<List<LearningProgress>> GetReviewListAsync(int customerId);

        /// <summary>
        /// Đếm số từ đã học
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<int> CountLearnedAsync(int customerId);

        /// <summary>
        /// Đếm số từ đã thuộc
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<int> CountMasteredAsync(int customerId);
    }
}
