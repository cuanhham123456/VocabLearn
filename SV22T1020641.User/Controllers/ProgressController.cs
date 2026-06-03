using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Learning;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller theo dõi tiến độ học tập
    /// </summary>
    [Authorize]
    public class ProgressController : BaseController
    {
        public async Task<IActionResult> Index(int page = 1)
        {
            var customerId = CustomerId;
            if (customerId == 0)
                return RedirectToAction("Login", "Account");

            // Thống kê tổng quan
            var stats = await StatisticsDataService.GetCustomerStatisticsAsync(customerId);
            ViewBag.Statistics = stats;

            // Thống kê theo chủ đề
            var categoryStats = await StatisticsDataService.GetCategoryStatisticsAsync(customerId);
            ViewBag.CategoryStatistics = categoryStats;

            // Lịch sử học tập (paged, page 1, 10 per page) - keep for paged UI
            var historyInput = new PaginationSearchInput
            {
                Page = 1,
                PageSize = 10
            };
            var recentHistoryPaged = await LearningDataService.ListHistoryAsync(customerId, historyInput);
            ViewBag.RecentHistoryPaged = recentHistoryPaged;

            // Recent activities list (always visible, latest N items)
            var recentList = await LearningDataService.GetRecentHistoryAsync(customerId, days: 7);
            ViewBag.RecentHistoryList = recentList;

            // Tiến độ học tập (paged, use 10 per page)
            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 10
            };
            var progress = await LearningDataService.ListProgressAsync(customerId, input);

            return View(progress);
        }

        /// <summary>
        /// Partial: Recent history (AJAX paged)
        /// </summary>
        public async Task<IActionResult> RecentHistory(int page = 1)
        {
            var customerId = CustomerId;
            if (customerId == 0)
                return RedirectToAction("Login", "Account");

            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 10
            };
            var historyPaged = await LearningDataService.ListHistoryAsync(customerId, input);
            return PartialView("_RecentHistory", historyPaged);
        }

        /// <summary>
        /// Partial: Recent activities simple list (always visible) - returns latest N items
        /// </summary>
        public async Task<IActionResult> RecentActivities()
        {
            var customerId = CustomerId;
            if (customerId == 0)
                return RedirectToAction("Login", "Account");

            var list = await LearningDataService.GetRecentHistoryAsync(customerId, days: 7);
            return PartialView("_RecentHistorySimple", list);
        }

        /// <summary>
        /// Partial: Progress list (AJAX)
        /// </summary>
        public async Task<IActionResult> ProgressList(int page = 1)
        {
            var customerId = CustomerId;
            if (customerId == 0)
                return RedirectToAction("Login", "Account");

            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 10
            };
            var progressPaged = await LearningDataService.ListProgressAsync(customerId, input);
            return PartialView("_ProgressList", progressPaged);
        }

        /// <summary>
        /// Danh sách từ cần ôn tập
        /// </summary>
        public async Task<IActionResult> Review()
        {
            var customerId = CustomerId;
            if (customerId == 0)
                return RedirectToAction("Login", "Account");

            var reviewList = await LearningDataService.GetReviewListAsync(customerId);
            return View(reviewList);
        }
    }
}
