using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.DataLayers.SQLServer;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Learning;

namespace SV22T1020641.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu thống kê
    /// </summary>
    public static class StatisticsDataService
    {
        private static readonly IStatisticsRepository statisticsDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static StatisticsDataService()
        {
            statisticsDB = new StatisticsRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Lấy thống kê học tập của ngưới học.
        /// </summary>
        public static async Task<Statistics> GetCustomerStatisticsAsync(int customerID)
        {
            return await statisticsDB.GetCustomerStatisticsAsync(customerID);
        }

        /// <summary>
        /// Lấy thống kê tổng quan cho Admin.
        /// </summary>
        public static async Task<AdminDashboardStatistics> GetAdminStatisticsAsync()
        {
            return await statisticsDB.GetAdminStatisticsAsync();
        }

        /// <summary>
        /// Lấy thống kê theo chủ đề.
        /// </summary>
        public static async Task<List<CategoryStatistics>> GetCategoryStatisticsAsync(int customerID)
        {
            return await statisticsDB.GetCategoryStatisticsAsync(customerID);
        }
    }
}
