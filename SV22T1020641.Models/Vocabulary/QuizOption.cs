namespace SV22T1020641.Models.Vocabulary
{
    /// <summary>
    /// Đáp án của câu hỏi Quiz
    /// </summary>
    public class QuizOption
    {
        /// <summary>
        /// Mã đáp án
        /// </summary>
        public int OptionID { get; set; }

        /// <summary>
        /// Mã câu hỏi
        /// </summary>
        public int QuizID { get; set; }

        /// <summary>
        /// Nội dung đáp án
        /// </summary>
        public string OptionText { get; set; } = string.Empty;

        /// <summary>
        /// Có phải đáp án đúng không?
        /// </summary>
        public bool IsCorrect { get; set; }

        /// <summary>
        /// Thứ tự hiển thị
        /// </summary>
        public int DisplayOrder { get; set; }
    }
}
