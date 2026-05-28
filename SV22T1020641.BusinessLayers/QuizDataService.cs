using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.DataLayers.SQLServer;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu Quiz và đáp án
    /// </summary>
    public static class QuizDataService
    {
        private static readonly IQuizRepository quizDB;
        private static readonly IQuizOptionRepository quizOptionDB;
        private static readonly IQuizResultRepository quizResultDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static QuizDataService()
        {
            quizDB = new QuizRepository(Configuration.ConnectionString);
            quizOptionDB = new QuizOptionRepository(Configuration.ConnectionString);
            quizResultDB = new QuizResultRepository(Configuration.ConnectionString);
        }

        #region Quiz

        /// <summary>
        /// Tìm kiếm và lấy danh sách câu hỏi dưới dạng phân trang.
        /// </summary>
        public static async Task<PagedResult<Quiz>> ListQuizzesAsync(PaginationSearchInput input)
        {
            return await quizDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin một câu hỏi.
        /// </summary>
        public static async Task<Quiz?> GetQuizAsync(int quizID)
        {
            return await quizDB.GetAsync(quizID);
        }

        /// <summary>
        /// Lấy câu hỏi kèm đáp án.
        /// </summary>
        public static async Task<Quiz?> GetQuizWithOptionsAsync(int quizID)
        {
            return await quizDB.GetWithOptionsAsync(quizID);
        }

        /// <summary>
        /// Bổ sung câu hỏi mới.
        /// </summary>
        public static async Task<int> AddQuizAsync(Quiz data)
        {
            return await quizDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật câu hỏi.
        /// </summary>
        public static async Task<bool> UpdateQuizAsync(Quiz data)
        {
            return await quizDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa câu hỏi.
        /// </summary>
        public static async Task<bool> DeleteQuizAsync(int quizID)
        {
            return await quizDB.DeleteAsync(quizID);
        }

        /// <summary>
        /// Kiểm tra câu hỏi có dữ liệu liên quan.
        /// </summary>
        public static async Task<bool> IsQuizUsedAsync(int quizID)
        {
            return await quizDB.IsUsedAsync(quizID);
        }

        /// <summary>
        /// Lấy câu hỏi theo chủ đề.
        /// </summary>
        public static async Task<List<Quiz>> GetQuizzesByCategoryAsync(int categoryID, int count = 0)
        {
            return await quizDB.GetByCategoryAsync(categoryID, count);
        }

        /// <summary>
        /// Lấy danh sách câu hỏi ngẫu nhiên.
        /// </summary>
        public static async Task<List<Quiz>> GetRandomQuizzesAsync(int count, int difficultyLevel = 0)
        {
            return await quizDB.GetRandomAsync(count, difficultyLevel);
        }

        #endregion

        #region QuizOption

        /// <summary>
        /// Lấy danh sách đáp án theo câu hỏi.
        /// </summary>
        public static async Task<List<QuizOption>> GetQuizOptionsAsync(int quizID)
        {
            return await quizOptionDB.GetByQuizAsync(quizID);
        }

        /// <summary>
        /// Thêm đáp án.
        /// </summary>
        public static async Task<int> AddQuizOptionAsync(QuizOption data)
        {
            return await quizOptionDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật đáp án.
        /// </summary>
        public static async Task<bool> UpdateQuizOptionAsync(QuizOption data)
        {
            return await quizOptionDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa đáp án.
        /// </summary>
        public static async Task<bool> DeleteQuizOptionAsync(int optionID)
        {
            return await quizOptionDB.DeleteAsync(optionID);
        }

        /// <summary>
        /// Xóa tất cả đáp án của câu hỏi.
        /// </summary>
        public static async Task<bool> DeleteQuizOptionsByQuizAsync(int quizID)
        {
            return await quizOptionDB.DeleteByQuizAsync(quizID);
        }

        /// <summary>
        /// Lấy đáp án đúng.
        /// </summary>
        public static async Task<QuizOption?> GetCorrectOptionAsync(int quizID)
        {
            return await quizOptionDB.GetCorrectOptionAsync(quizID);
        }

        #endregion

        #region QuizResult

        /// <summary>
        /// Lưu kết quả làm quiz.
        /// </summary>
        public static async Task<int> SaveQuizResultAsync(QuizResult data)
        {
            return await quizResultDB.AddAsync(data);
        }

        /// <summary>
        /// Lấy lịch sử làm quiz.
        /// </summary>
        public static async Task<PagedResult<QuizResult>> GetQuizHistoryAsync(int customerID, PaginationSearchInput input)
        {
            return await quizResultDB.GetHistoryAsync(customerID, input);
        }

        /// <summary>
        /// Đếm số câu đúng.
        /// </summary>
        public static async Task<int> CountCorrectAnswersAsync(int customerID)
        {
            return await quizResultDB.CountCorrectAsync(customerID);
        }

        /// <summary>
        /// Đếm số câu sai.
        /// </summary>
        public static async Task<int> CountWrongAnswersAsync(int customerID)
        {
            return await quizResultDB.CountWrongAsync(customerID);
        }

        #endregion
    }
}
