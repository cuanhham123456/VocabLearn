using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Learning;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller xem và tìm kiếm từ vựng
    /// </summary>
    [Authorize]
    public class VocabularyController : BaseController
    {
        public async Task<IActionResult> Index(int page = 1, string searchValue = "", int categoryId = 0)
        {
            var categories = await VocabularyDataService.GetActiveCategoriesAsync();
            ViewBag.Categories = categories;
            ViewBag.CategoryID = categoryId;

            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 20,
                SearchValue = searchValue
            };

            var data = categoryId > 0
                ? await VocabularyDataService.ListVocabulariesByCategoryAsync(input, categoryId)
                : await VocabularyDataService.ListVocabulariesAsync(input);

            // Nếu người dùng đã đăng nhập, lấy tiến độ (nếu có) cho từng từ trên trang để hiển thị "Tự đánh giá"
            var customerId = CustomerId;
            if (customerId > 0 && data?.DataItems?.Any() == true)
            {
                var tasks = data.DataItems.Select(v => LearningDataService.GetProgressAsync(customerId, v.VocabularyID)).ToList();
                var results = await Task.WhenAll(tasks);

                var progressMap = new Dictionary<int, LearningProgress>();
                foreach (var prog in results.Where(p => p != null)!)
                {
                    progressMap[prog!.VocabularyID] = prog!;
                }

                ViewBag.ProgressMap = progressMap;
            }

            return View(data);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var vocab = await VocabularyDataService.GetVocabularyAsync(id);
            if (vocab == null)
                return RedirectToAction("Index");

            // Lấy tiến độ học nếu đã đăng nhập
            var customerId = CustomerId;
            if (customerId > 0)
            {
                var progress = await LearningDataService.GetProgressAsync(customerId, id);
                ViewBag.Progress = progress;

                if (progress != null)
                {
                    // Compute user-friendly label and full sentence like: Đánh giá từ "employee" khó
                    string label = progress.DifficultyLevel == 1
                        ? "Dễ"
                        : progress.DifficultyLevel == 2
                            ? "Trung bình"
                            : "Khó";

                    ViewBag.UserDifficultyText = $"Đánh giá từ \"{vocab.Word}\" {label}";
                }
            }

            return View(vocab);
        }

        [HttpPost]
        public async Task<IActionResult> SetDifficulty(int vocabularyId, int difficultyLevel)
        {
            var customerId = CustomerId;
            if (customerId == 0)
                return Unauthorized();

            await LearningDataService.SetDifficultyAsync(customerId, vocabularyId, difficultyLevel);

            // Thêm lịch sử
            await LearningDataService.AddHistoryAsync(new LearningHistory
            {
                CustomerID = customerId,
                VocabularyID = vocabularyId,
                ActivityType = "difficulty",
                Detail = $"Đánh dấu độ khó: {difficultyLevel}"
            });

            return Ok();
        }
    }
}
