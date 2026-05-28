using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Learning;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller học tập bằng Flashcard
    /// </summary>
    public class FlashcardController : Controller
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
    }
}
