namespace SV22T1020641.Models.Learning
{
    /// <summary>
    /// Lịch sử học tập của ngưới học
    /// </summary>
    public class LearningHistory
    {
        /// <summary>
        /// Mã lịch sử
        /// </summary>
        public int HistoryID { get; set; }

        /// <summary>
        /// Mã ngưới học
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// Tên ngưới học (tính toán)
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
        /// Loại hoạt động (flashcard, quiz, review)
        /// </summary>
        public string ActivityType { get; set; } = string.Empty;

        /// <summary>
        /// Chi tiết hoạt động
        /// </summary>
        public string? Detail { get; set; }

        /// <summary>
        /// Điểm số (nếu có)
        /// </summary>
        public int? Score { get; set; }

        /// <summary>
        /// Ngày thực hiện
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
