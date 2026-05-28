using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Common;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller xem và tìm kiếm từ vựng
    /// </summary>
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
            await LearningDataService.AddHistoryAsync(new SV22T1020641.Models.Learning.LearningHistory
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
