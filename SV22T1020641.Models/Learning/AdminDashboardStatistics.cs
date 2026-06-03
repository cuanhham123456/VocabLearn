namespace SV22T1020641.Models.Learning
{
    /// <summary>
    /// Thống kê tổng quan cho Admin Dashboard
    /// </summary>
    public class AdminDashboardStatistics
    {
        /// <summary>
        /// Tổng số người học
        /// </summary>
        public int TotalCustomers { get; set; }

        /// <summary>
        /// Tổng số chủ đề từ vựng
        /// </summary>
        public int TotalCategories { get; set; }

        /// <summary>
        /// Tổng số từ vựng
        /// </summary>
        public int TotalVocabularies { get; set; }

        /// <summary>
        /// Tổng số câu hỏi Quiz
        /// </summary>
        public int TotalQuizzes { get; set; }

        /// <summary>
        /// Tổng số flashcard
        /// </summary>
        public int TotalFlashcards { get; set; }

        /// <summary>
        /// Tổng số lần làm quiz
        /// </summary>
        public int TotalQuizAttempts { get; set; }

        /// <summary>
        /// Tổng số từ đã được học
        /// </summary>
        public int TotalWordsLearned { get; set; }

        /// <summary>
        /// Tỷ lệ đúng trung bình (%)
        /// </summary>
        public double AverageCorrectRate { get; set; }

        /// <summary>
        /// Số người học mới trong tháng
        /// </summary>
        public int NewCustomersThisMonth { get; set; }

        /// <summary>
        /// Top chủ đề được học nhiều nhất
        /// </summary>
        public List<CategoryStatistics> TopCategories { get; set; } = new List<CategoryStatistics>();
    }
}
