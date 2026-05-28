namespace SV22T1020641.Models.Vocabulary
{
    /// <summary>
    /// Từ vựng
    /// </summary>
    public class Vocabulary
    {
        /// <summary>
        /// Mã từ vựng
        /// </summary>
        public int VocabularyID { get; set; }

        /// <summary>
        /// Từ tiếng Anh
        /// </summary>
        public string Word { get; set; } = string.Empty;

        /// <summary>
        /// Định nghĩa tiếng Anh
        /// </summary>
        public string Definition { get; set; } = string.Empty;

        /// <summary>
        /// Nghĩa tiếng Việt
        /// </summary>
        public string Meaning { get; set; } = string.Empty;

        /// <summary>
        /// Phiên âm
        /// </summary>
        public string? Pronunciation { get; set; }

        /// <summary>
        /// Từ loại (noun, verb, adjective, ...)
        /// </summary>
        public string? PartOfSpeech { get; set; }

        /// <summary>
        /// Câu ví dụ tiếng Anh
        /// </summary>
        public string? ExampleSentence { get; set; }

        /// <summary>
        /// Bản dịch câu ví dụ
        /// </summary>
        public string? ExampleTranslation { get; set; }

        /// <summary>
        /// Mã chủ đề
        /// </summary>
        public int CategoryID { get; set; }

        /// <summary>
        /// Tên chủ đề (tính toán)
        /// </summary>
        public string? CategoryName { get; set; }

        /// <summary>
        /// Mức độ khó (1: Dễ, 2: Trung bình, 3: Khó)
        /// </summary>
        public int DifficultyLevel { get; set; }

        /// <summary>
        /// Đường dẫn hình ảnh minh họa
        /// </summary>
        public string? ImageURL { get; set; }

        /// <summary>
        /// Đường dẫn file audio phát âm
        /// </summary>
        public string? AudioURL { get; set; }

        /// <summary>
        /// Có đang hoạt động không?
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Ngày tạo
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Ngày cập nhật
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }
}
