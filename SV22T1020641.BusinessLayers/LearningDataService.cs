using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.DataLayers.SQLServer;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Learning;

namespace SV22T1020641.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu học tập
    /// </summary>
    public static class LearningDataService
    {
        private static readonly ILearningProgressRepository progressDB;
        private static readonly ILearningHistoryRepository historyDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static LearningDataService()
        {
            progressDB = new LearningProgressRepository(Configuration.ConnectionString);
            historyDB = new LearningHistoryRepository(Configuration.ConnectionString);
        }

        #region LearningProgress

        /// <summary>
        /// Lấy danh sách tiến độ học tập của người học.
        /// </summary>
        public static async Task<PagedResult<LearningProgress>> ListProgressAsync(int customerID, PaginationSearchInput input)
        {
            return await progressDB.ListByCustomerAsync(customerID, input);
        }

        /// <summary>
        /// Lấy tiến độ của một từ vựng.
        /// </summary>
        public static async Task<LearningProgress?> GetProgressAsync(int customerID, int vocabularyID)
        {
            return await progressDB.GetAsync(customerID, vocabularyID);
        }

        /// <summary>
        /// Lưu tiến độ học tập.
        /// </summary>
        public static async Task<bool> SaveProgressAsync(LearningProgress data)
        {
            return await progressDB.SaveAsync(data);
        }

        /// <summary>
        /// Đánh dấu mức độ khó cho từ vựng.
        /// </summary>
        public static async Task<bool> SetDifficultyAsync(int customerID, int vocabularyID, int difficultyLevel)
        {
            return await progressDB.SetDifficultyAsync(customerID, vocabularyID, difficultyLevel);
        }

        /// <summary>
        /// Đánh dấu đã thuộc từ vựng.
        /// </summary>
        public static async Task<bool> SetMasteredAsync(int customerID, int vocabularyID, bool isMastered)
        {
            return await progressDB.SetMasteredAsync(customerID, vocabularyID, isMastered);
        }

        /// <summary>
        /// Lấy danh sách từ cần ôn tập.
        /// </summary>
        public static async Task<List<LearningProgress>> GetReviewListAsync(int customerID)
        {
            return await progressDB.GetReviewListAsync(customerID);
        }

        /// <summary>
        /// Đếm số từ đã học.
        /// </summary>
        public static async Task<int> CountLearnedAsync(int customerID)
        {
            return await progressDB.CountLearnedAsync(customerID);
        }

        /// <summary>
        /// Đếm số từ đã thuộc.
        /// </summary>
        public static async Task<int> CountMasteredAsync(int customerID)
        {
            return await progressDB.CountMasteredAsync(customerID);
        }

        #endregion

        #region LearningHistory

        /// <summary>
        /// Thêm lịch sử học tập.
        /// </summary>
        public static async Task<int> AddHistoryAsync(LearningHistory data)
        {
            return await historyDB.AddAsync(data);
        }

        /// <summary>
        /// Lấy lịch sử học tập của người học.
        /// </summary>
        public static async Task<PagedResult<LearningHistory>> ListHistoryAsync(int customerID, PaginationSearchInput input)
        {
            return await historyDB.ListByCustomerAsync(customerID, input);
        }

        /// <summary>
        /// Lấy lịch sử học gần đây.
        /// </summary>
        public static async Task<List<LearningHistory>> GetRecentHistoryAsync(int customerID, int days = 7)
        {
            return await historyDB.GetRecentAsync(customerID, days);
        }

        /// <summary>
        /// Lấy ngày học gần nhất.
        /// </summary>
        public static async Task<DateTime?> GetLastStudyDateAsync(int customerID)
        {
            return await historyDB.GetLastStudyDateAsync(customerID);
        }

        #endregion
    }
}
