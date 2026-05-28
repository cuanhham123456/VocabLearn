namespace SV22T1020641.Models.Vocabulary
{
    /// <summary>
    /// Chủ đề từ vựng
    /// </summary>
    public class VocabularyCategory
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
        /// Mô tả chủ đề
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Icon hiển thị
        /// </summary>
        public string? Icon { get; set; }

        /// <summary>
        /// Thứ tự hiển thị
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Có đang hoạt động không?
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Số lượng từ vựng trong chủ đề (tính toán)
        /// </summary>
        public int WordCount { get; set; }
    }
}
