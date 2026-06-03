using SV22T1020641.Models.Learning;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu thống kê
    /// </summary>
    public interface IStatisticsRepository
    {
        /// <summary>
        /// Lấy thống kê học tập của người học
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<Statistics> GetCustomerStatisticsAsync(int customerId);

        /// <summary>
        /// Lấy thống kê tổng quan cho Admin
        /// </summary>
        /// <returns></returns>
        Task<AdminDashboardStatistics> GetAdminStatisticsAsync();

        /// <summary>
        /// Lấy thống kê theo chủ đề
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<List<CategoryStatistics>> GetCategoryStatisticsAsync(int customerId);
    }
}
