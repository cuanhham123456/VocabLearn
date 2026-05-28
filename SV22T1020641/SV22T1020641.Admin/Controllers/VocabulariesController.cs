using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý từ vựng
    /// </summary>
    public class VocabulariesController : Controller
    {
        [Authorize(Roles = $"{WebUserRoles.DataManager},{WebUserRoles.Administrator}")]

        public async Task<IActionResult> Index(int page = 1, string searchValue = "", int categoryId = 0)
        {
            var categories = await VocabularyDataService.GetActiveCategoriesAsync();
            ViewBag.Categories = categories;
            ViewBag.CategoryID = categoryId;

            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 15,
                SearchValue = searchValue
            };

            PagedResult<Vocabulary> data;
            if (categoryId > 0)
                data = await VocabularyDataService.ListVocabulariesByCategoryAsync(input, categoryId);
            else
                data = await VocabularyDataService.ListVocabulariesAsync(input);

            return View(data);
        }

        public async Task<IActionResult> Edit(int id = 0)
        {
            var categories = await VocabularyDataService.GetActiveCategoriesAsync();
            ViewBag.Categories = categories;

            Vocabulary? model = id == 0
                ? new Vocabulary()
                : await VocabularyDataService.GetVocabularyAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Vocabulary data)
        {
            if (string.IsNullOrWhiteSpace(data.Word))
            {
                ModelState.AddModelError(nameof(data.Word), "Từ vựng không được để trống");
                return View("Edit", data);
            }

            // Meaning is required by DB
            if (string.IsNullOrWhiteSpace(data.Meaning))
            {
                ModelState.AddModelError(nameof(data.Meaning), "Nghĩa không được để trống");
                return View("Edit", data);
            }

            // Definition is required by DB (NOT NULL) — validate to avoid SQL exception
            if (string.IsNullOrWhiteSpace(data.Definition))
            {
                ModelState.AddModelError(nameof(data.Definition), "Định nghĩa không được để trống");
                return View("Edit", data);
            }

            if (data.VocabularyID == 0)
            {
                int id = await VocabularyDataService.AddVocabularyAsync(data);
                TempData["Success"] = "Bổ sung từ vựng thành công!";
            }
            else
            {
                bool result = await VocabularyDataService.UpdateVocabularyAsync(data);
                TempData["Success"] = "Cập nhật từ vựng thành công!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (await VocabularyDataService.IsVocabularyUsedAsync(id))
            {
                TempData["Error"] = "Không thể xóa từ vựng này vì có dữ liệu liên quan!";
                return RedirectToAction("Index");
            }

            bool result = await VocabularyDataService.DeleteVocabularyAsync(id);
            if (result)
                TempData["Success"] = "Xóa từ vựng thành công!";
            else
                TempData["Error"] = "Xóa từ vựng thất bại!";

            return RedirectToAction("Index");
        }
    }
}