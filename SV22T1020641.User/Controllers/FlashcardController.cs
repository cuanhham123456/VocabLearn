using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Learning;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller học tập bằng Flashcard
    /// </summary>
    [Authorize]
    public class FlashcardController : BaseController
    {
        public async Task<IActionResult> Index(int categoryId = 0)
        {
            var categories = await VocabularyDataService.GetActiveCategoriesAsync();
            ViewBag.Categories = categories;
            ViewBag.CategoryID = categoryId;

            var flashcards = await FlashcardDataService.GetRandomFlashcardsAsync(20, categoryId);
            return View(flashcards);
        }

        /// <summary>
        /// Lấy flashcard theo chủ đề (AJAX)
        /// </summary>
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var flashcards = await FlashcardDataService.GetFlashcardsByCategoryAsync(categoryId);
            return PartialView("_FlashcardList", flashcards);
        }

        /// <summary>
        /// AJAX: Cập nhật tiến độ khi người dùng bấm "Đã biết" hoặc "Cần ôn lại"
        /// Body JSON: { "VocabularyId": 123, "IsMastered": true }
        /// Trả về JSON gồm trạng thái và thống kê cập nhật (tổng đã học / đã thuộc và thống kê theo chủ đề).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SetMastered([FromBody] SetMasteredRequest request)
        {
            // Use BaseController.CustomerId
            int customerId = CustomerId;
            if (customerId == 0 && HttpContext?.Items != null && HttpContext.Items.ContainsKey("CustomerId"))
            {
                if (HttpContext.Items["CustomerId"] is int cid)
                {
                    customerId = cid;
                }
                else if (HttpContext.Items["CustomerId"] is long cl) // handle boxed long
                {
                    customerId = (int)cl;
                }
                else if (HttpContext.Items["CustomerId"] is string cs && int.TryParse(cs, out var parsed))
                {
                    customerId = parsed;
                }
            }

            if (customerId == 0)
                return Unauthorized();

            if (request == null || request.VocabularyId <= 0)
                return BadRequest("Invalid payload");

            var now = DateTime.Now;

            // Load existing progress (if any)
            var progress = await LearningDataService.GetProgressAsync(customerId, request.VocabularyId);

            if (progress == null)
            {
                // Create new progress row with sensible defaults
                progress = new LearningProgress
                {
                    CustomerID = customerId,
                    VocabularyID = request.VocabularyId,
                    DifficultyLevel = 1,
                    ReviewCount = 0,
                    CorrectCount = 0,
                    WrongCount = 0,
                    LastReviewedAt = null,
                    NextReviewAt = null,
                    IsMastered = false,
                    CreatedAt = now,
                    UpdatedAt = now
                };
            }

            // Update stats
            progress.ReviewCount += 1;
            if (request.IsMastered)
                progress.CorrectCount += 1;
            else
                progress.WrongCount += 1;

            progress.LastReviewedAt = now;
            // Simple spaced repetition: if known, schedule later; otherwise sooner.
            progress.NextReviewAt = request.IsMastered ? now.AddDays(7) : now.AddDays(1);
            // If user marks as known, set IsMastered true; otherwise keep existing value or false.
            progress.IsMastered = request.IsMastered ? true : progress.IsMastered;

            // Persist progress (SaveAsync will insert or update)
            var saved = await LearningDataService.SaveProgressAsync(progress);

            if (!saved)
                return StatusCode(500, "Failed to save progress");

            // Build friendly history detail: Đánh giá từ "apple" đã biết
            var vocab = await VocabularyDataService.GetVocabularyAsync(request.VocabularyId);
            var word = vocab?.Word ?? request.VocabularyId.ToString();
            var userLabel = request.IsMastered ? "đã biết" : "cần ôn lại";
            var detailText = $"Đánh giá từ \"{word}\" {userLabel}";

            // Add learning history detail
            await LearningDataService.AddHistoryAsync(new LearningHistory
            {
                CustomerID = customerId,
                VocabularyID = request.VocabularyId,
                ActivityType = "flashcard",
                Detail = detailText,
                Score = request.IsMastered ? 1 : 0,
                CreatedAt = now
            });

            // Return updated aggregate stats so client can refresh UI
            var learnedCount = await LearningDataService.CountLearnedAsync(customerId);
            var masteredCount = await LearningDataService.CountMasteredAsync(customerId);
            var categoryStats = await StatisticsDataService.GetCategoryStatisticsAsync(customerId);

            return Ok(new
            {
                success = true,
                learnedCount,
                masteredCount,
                categoryStatistics = categoryStats
            });
        }
    }
}
