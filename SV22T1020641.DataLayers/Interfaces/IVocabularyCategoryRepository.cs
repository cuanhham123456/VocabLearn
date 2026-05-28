using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên VocabularyCategory
    /// </summary>
    public interface IVocabularyCategoryRepository : IGenericRepository<VocabularyCategory>
    {
        /// <summary>
        /// Lấy danh sách tất cả chủ đề đang hoạt động
        /// </summary>
        /// <returns></returns>
        Task<List<VocabularyCategory>> GetActiveCategoriesAsync();
    }
}
