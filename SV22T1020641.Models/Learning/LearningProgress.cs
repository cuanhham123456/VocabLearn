namespace SV22T1020641.Models.Learning
{
    /// <summary>
    /// Tiến độ học tập của người học
    /// </summary>
    public class LearningProgress
    {
        /// <summary>
        /// Mã tiến độ
        /// </summary>
        public int ProgressID { get; set; }

        /// <summary>
        /// Mã người học
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// Tên người học (tính toán)
        /// </summary>
        public string? CustomerName { get; set; }

        /// <summary>
        /// Mã từ vựng
        /// </summary>
        public int VocabularyID { get; set; }

        /// <summary>
        /// Từ vựng (tính toán)
        /// </summary>
        public string? Word { get; set; }

        /// <summary>
        /// Nghĩa của từ (tính toán)
        /// </summary>
        public string? Meaning { get; set; }

        /// <summary>
        /// Mức độ khó đánh dấu bởi người học (1: Dễ, 2: Trung bình, 3: Khó)
        /// </summary>
        public int DifficultyLevel { get; set; }

        /// <summary>
        /// Số lần ôn tập
        /// </summary>
        public int ReviewCount { get; set; }

        /// <summary>
        /// Số lần trả lờ đúng
        /// </summary>
        public int CorrectCount { get; set; }

        /// <summary>
        /// Số lần trả lờ sai
        /// </summary>
        public int WrongCount { get; set; }

        /// <summary>
        /// Lần ôn tập gần nhất
        /// </summary>
        public DateTime? LastReviewedAt { get; set; }

        /// <summary>
        /// Lần ôn tập tiếp theo
        /// </summary>
        public DateTime? NextReviewAt { get; set; }

        /// <summary>
        /// Đã thuộc chưa?
        /// </summary>
        public bool IsMastered { get; set; }

        /// <summary>
        /// Ngày tạo
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Ngày cập nhật
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Tỷ lệ đúng (%)
        /// </summary>
        public double AccuracyRate
        {
            get
            {
                int total = CorrectCount + WrongCount;
                return total == 0 ? 0 : Math.Round((double)CorrectCount / total * 100, 2);
            }
        }
    }
}
