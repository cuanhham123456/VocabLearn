namespace SV22T1020641.Models.Vocabulary
{
    /// <summary>
    /// Flashcard học tập
    /// </summary>
    public class Flashcard
    {
        /// <summary>
        /// Mã flashcard
        /// </summary>
        public int FlashcardID { get; set; }

        /// <summary>
        /// Mã từ vựng
        /// </summary>
        public int VocabularyID { get; set; }

        /// <summary>
        /// Từ vựng (tính toán)
        /// </summary>
        public string? Word { get; set; }

        /// <summary>
        /// Nội dung mặt trước (tiếng Anh)
        /// </summary>
        public string FrontContent { get; set; } = string.Empty;

        /// <summary>
        /// Nội dung mặt sau (tiếng Việt + giải thích)
        /// </summary>
        public string BackContent { get; set; } = string.Empty;

        /// <summary>
        /// Ghi chú thêm
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// Có đang hoạt động không?
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Ngày tạo
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
