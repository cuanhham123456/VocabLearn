namespace SV22T1020641.Models.Learning
{
    /// <summary>
    /// Thống kê kết quả học tập
    /// </summary>
    public class Statistics
    {
        /// <summary>
        /// Mã người học
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// Tổng số từ đã học
        /// </summary>
        public int TotalWordsLearned { get; set; }

        /// <summary>
        /// Tổng số từ đã thuộc
        /// </summary>
        public int TotalWordsMastered { get; set; }

        /// <summary>
        /// Tổng số câu hỏi đã làm
        /// </summary>
        public int TotalQuizQuestions { get; set; }

        /// <summary>
        /// Số câu trả lờ đúng
        /// </summary>
        public int CorrectAnswers { get; set; }

        /// <summary>
        /// Số câu trả lờ sai
        /// </summary>
        public int WrongAnswers { get; set; }

        /// <summary>
        /// Tỷ lệ đúng (%)
        /// </summary>
        public double CorrectRate
        {
            get
            {
                int total = CorrectAnswers + WrongAnswers;
                return total == 0 ? 0 : Math.Round((double)CorrectAnswers / total * 100, 2);
            }
        }

        /// <summary>
        /// Số lần ôn tập flashcard
        /// </summary>
        public int FlashcardReviewCount { get; set; }

        /// <summary>
        /// Ngày học gần nhất
        /// </summary>
        public DateTime? LastStudyDate { get; set; }

        /// <summary>
        /// Số ngày học liên tiếp
        /// </summary>
        public int StreakDays { get; set; }
    }
}
