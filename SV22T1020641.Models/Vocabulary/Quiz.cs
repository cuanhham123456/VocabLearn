namespace SV22T1020641.Models.Vocabulary
{
    /// <summary>
    /// Câu hỏi Quiz trắc nghiệm
    /// </summary>
    public class Quiz
    {
        /// <summary>
        /// Mã câu hỏi
        /// </summary>
        public int QuizID { get; set; }

        /// <summary>
        /// Nội dung câu hỏi
        /// </summary>
        public string QuestionText { get; set; } = string.Empty;

        /// <summary>
        /// Loại câu hỏi (multiple_choice, true_false, fill_in_blank)
        /// </summary>
        public string QuestionType { get; set; } = "multiple_choice";

        /// <summary>
        /// Mã chủ đề
        /// </summary>
        public int? CategoryID { get; set; }

        /// <summary>
        /// Tên chủ đề (tính toán)
        /// </summary>
        public string? CategoryName { get; set; }

        /// <summary>
        /// Mã từ vựng liên quan
        /// </summary>
        public int? VocabularyID { get; set; }

        /// <summary>
        /// Từ vựng liên quan (tính toán)
        /// </summary>
        public string? Word { get; set; }

        /// <summary>
        /// Mức độ khó (1: Dễ, 2: Trung bình, 3: Khó)
        /// </summary>
        public int DifficultyLevel { get; set; }

        /// <summary>
        /// Giải thích đáp án
        /// </summary>
        public string? Explanation { get; set; }

        /// <summary>
        /// Có đang hoạt động không?
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Ngày tạo
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Danh sách các đáp án
        /// </summary>
        public List<QuizOption> Options { get; set; } = new List<QuizOption>();
    }
}
