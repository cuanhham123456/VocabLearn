namespace SV22T1020641.Models.Learning
{
    /// <summary>
    /// Thống kê theo chủ đề
    /// </summary>
    public class CategoryStatistics
    {
        /// <summary>
        /// Mã chủ đề
        /// </summary>
        public int CategoryID { get; set; }

        /// <summary>
        /// Tên chủ đề
        /// </summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>
        /// Số từ đã học trong chủ đề
        /// </summary>
        public int WordsLearned { get; set; }

        /// <summary>
        /// Tổng số từ trong chủ đề
        /// </summary>
        public int TotalWords { get; set; }

        /// <summary>
        /// Số câu hỏi đã làm
        /// </summary>
        public int QuizAttempts { get; set; }

        /// <summary>
        /// Số câu đúng
        /// </summary>
        public int CorrectAnswers { get; set; }

        /// <summary>
        /// Tỷ lệ đúng (%)
        /// </summary>
        public double CorrectRate
        {
            get
            {
                int total = CorrectAnswers + (QuizAttempts > 0 ? QuizAttempts * 4 - CorrectAnswers : 0);
                return total == 0 ? 0 : Math.Round((double)CorrectAnswers / total * 100, 2);
            }
        }

        /// <summary>
        /// Tiến độ học (%)
        /// </summary>
        public double ProgressPercent
        {
            get
            {
                return TotalWords == 0 ? 0 : Math.Round((double)WordsLearned / TotalWords * 100, 2);
            }
        }
    }
}
