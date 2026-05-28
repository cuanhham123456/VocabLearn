using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý Flashcard
    /// </summary>
    public class FlashcardsController : Controller
    {
        [Authorize(Roles = $"{WebUserRoles.DataManager},{WebUserRoles.Administrator}")]
        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 9,
                SearchValue = searchValue
            };

            var data = await FlashcardDataService.ListFlashcardsAsync(input);
            return View(data);
        }

        public async Task<IActionResult> Edit(int id = 0)
        {
            // Categories dùng để lọc/hiển thị theo chủ đề
            var vocabCategories = await VocabularyDataService.GetActiveCategoriesAsync();
            ViewBag.Categories = vocabCategories;

            // Load model first (new or existing)
            var model = id == 0
                ? new Flashcard()
                : await FlashcardDataService.GetFlashcardAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            // Lấy danh sách từ vựng (tất cả) để lọc
            var vocabInput = new PaginationSearchInput
            {
                Page = 1,
                PageSize = 0 // 0 = tất cả
            };
            var vocabPaged = await VocabularyDataService.ListVocabulariesAsync(vocabInput);
            var allVocabularies = vocabPaged.DataItems ?? new List<Vocabulary>();

            // Lấy danh sách flashcards để biết vocabulary nào đã có flashcard
            var flashcardInput = new PaginationSearchInput
            {
                Page = 1,
                PageSize = 0 // lấy tất cả flashcards
            };
            var flashcardPaged = await FlashcardDataService.ListFlashcardsAsync(flashcardInput);
            var usedVocabularyIds = new HashSet<int>(flashcardPaged.DataItems?.Select(f => f.VocabularyID) ?? Enumerable.Empty<int>());

            // Nếu tạo mới: chỉ show các từ chưa có flashcard.
            // Nếu chỉnh sửa: cho phép các từ chưa có flashcard + từ đang được chọn trong flashcard hiện tại.
            List<Vocabulary> availableVocabularies;
            if (model.FlashcardID == 0)
            {
                availableVocabularies = allVocabularies.Where(v => !usedVocabularyIds.Contains(v.VocabularyID)).ToList();
            }
            else
            {
                availableVocabularies = allVocabularies
                    .Where(v => !usedVocabularyIds.Contains(v.VocabularyID) || v.VocabularyID == model.VocabularyID)
                    .ToList();
            }

            ViewBag.Vocabularies = availableVocabularies;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Flashcard data)
        {
            if (data.VocabularyID == 0)
            {
                ModelState.AddModelError(nameof(data.VocabularyID), "Vui lòng chọn từ vựng");
                return View("Edit", data);
            }

            if (string.IsNullOrWhiteSpace(data.FrontContent))
            {
                ModelState.AddModelError(nameof(data.FrontContent), "Nội dung mặt trước không được để trống");
                return View("Edit", data);
            }

            if (data.FlashcardID == 0)
            {
                int id = await FlashcardDataService.AddFlashcardAsync(data);
                TempData["Success"] = "Bổ sung flashcard thành công!";
            }
            else
            {
                bool result = await FlashcardDataService.UpdateFlashcardAsync(data);
                TempData["Success"] = "Cập nhật flashcard thành công!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            bool result = await FlashcardDataService.DeleteFlashcardAsync(id);
            if (result)
                TempData["Success"] = "Xóa flashcard thành công!";
            else
                TempData["Error"] = "Xóa flashcard thất bại!";

            return RedirectToAction("Index");
        }
    }
}
