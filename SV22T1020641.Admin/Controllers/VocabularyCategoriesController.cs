using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý chủ đề từ vựng
    /// </summary>
    public class VocabularyCategoriesController : Controller
    {
        [Authorize(Roles = $"{WebUserRoles.DataManager},{WebUserRoles.Administrator}")]

        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 10,
                SearchValue = searchValue
            };

            var data = await VocabularyDataService.ListCategoriesAsync(input);
            return View(data);
        }

        public async Task<IActionResult> Edit(int id = 0)
        {
            VocabularyCategory? model = id == 0
                ? new VocabularyCategory()
                : await VocabularyDataService.GetCategoryAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Save(VocabularyCategory data)
        {
            if (string.IsNullOrWhiteSpace(data.CategoryName))
            {
                ModelState.AddModelError(nameof(data.CategoryName), "Tên chủ đề không được để trống");
                return View("Edit", data);
            }

            if (data.CategoryID == 0)
            {
                int id = await VocabularyDataService.AddCategoryAsync(data);
                TempData["Success"] = "Bổ sung chủ đề thành công!";
            }
            else
            {
                bool result = await VocabularyDataService.UpdateCategoryAsync(data);
                TempData["Success"] = "Cập nhật chủ đề thành công!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (await VocabularyDataService.IsCategoryUsedAsync(id))
            {
                TempData["Error"] = "Không thể xóa chủ đề này vì có từ vựng thuộc chủ đề!";
                return RedirectToAction("Index");
            }

            bool result = await VocabularyDataService.DeleteCategoryAsync(id);
            if (result)
                TempData["Success"] = "Xóa chủ đề thành công!";
            else
                TempData["Error"] = "Xóa chủ đề thất bại!";

            return RedirectToAction("Index");
        }
    }
}
