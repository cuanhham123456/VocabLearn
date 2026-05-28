using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên QuizOption
    /// </summary>
    public interface IQuizOptionRepository
    {
        /// <summary>
        /// Lấy danh sách đáp án theo câu hỏi
        /// </summary>
        /// <param name="quizId"></param>
        /// <returns></returns>
        Task<List<QuizOption>> GetByQuizAsync(int quizId);

        /// <summary>
        /// Thêm đáp án
        /// </summary>
        /// <param name="option"></param>
        /// <returns></returns>
        Task<int> AddAsync(QuizOption option);

        /// <summary>
        /// Cập nhật đáp án
        /// </summary>
        /// <param name="option"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(QuizOption option);

        /// <summary>
        /// Xóa đáp án
        /// </summary>
        /// <param name="optionId"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int optionId);

        /// <summary>
        /// Xóa tất cả đáp án của một câu hỏi
        /// </summary>
        /// <param name="quizId"></param>
        /// <returns></returns>
        Task<bool> DeleteByQuizAsync(int quizId);

        /// <summary>
        /// Lấy đáp án đúng của câu hỏi
        /// </summary>
        /// <param name="quizId"></param>
        /// <returns></returns>
        Task<QuizOption?> GetCorrectOptionAsync(int quizId);
    }
}
