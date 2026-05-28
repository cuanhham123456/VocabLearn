namespace SV22T1020641.Models.Vocabulary
{
    /// <summary>
    /// Kết quả làm Quiz của ngưới học
    /// </summary>
    public class QuizResult
    {
        /// <summary>
        /// Mã kết quả
        /// </summary>
        public int ResultID { get; set; }

        /// <summary>
        /// Mã ngưới học
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// Tên ngưới học (tính toán)
        /// </summary>
        public string? CustomerName { get; set; }

        /// <summary>
        /// Mã câu hỏi
        /// </summary>
        public int QuizID { get; set; }

        /// <summary>
        /// Nội dung câu hỏi (tính toán)
        /// </summary>
        public string? QuestionText { get; set; }

        /// <summary>
        /// Mã đáp án đã chọn
        /// </summary>
        public int? SelectedOptionID { get; set; }

        /// <summary>
        /// Có trả lờ đúng không?
        /// </summary>
        public bool IsCorrect { get; set; }

        /// <summary>
        /// Thờ gian làm (giây)
        /// </summary>
        public int? TimeTaken { get; set; }

        /// <summary>
        /// Thờ điểm hoàn thành
        /// </summary>
        public DateTime CompletedAt { get; set; }
    }
}
