using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý Quiz
    /// </summary>
    public class QuizzesController : Controller
    {
        [Authorize(Roles = $"{WebUserRoles.DataManager},{WebUserRoles.Administrator}")]

        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 15,
                SearchValue = searchValue
            };

            var data = await QuizDataService.ListQuizzesAsync(input);
            return View(data);
        }

        public async Task<IActionResult> Edit(int id = 0)
        {
            var categories = await VocabularyDataService.GetActiveCategoriesAsync();
            ViewBag.Categories = categories;

            var vocabularies = await VocabularyDataService.GetRandomVocabulariesAsync(100);
            ViewBag.Vocabularies = vocabularies;

            Quiz? model;
            if (id == 0)
            {
                model = new Quiz();
                model.Options = new List<QuizOption>
                {
                    new QuizOption(),
                    new QuizOption(),
                    new QuizOption(),
                    new QuizOption()
                };
            }
            else
            {
                model = await QuizDataService.GetQuizWithOptionsAsync(id);
            }

            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Quiz data, List<QuizOption> options)
        {
            if (string.IsNullOrWhiteSpace(data.QuestionText))
            {
                ModelState.AddModelError(nameof(data.QuestionText), "Câu hỏi không được để trống");
                return View("Edit", data);
            }

            // Lưu câu hỏi
            int quizId;
            if (data.QuizID == 0)
            {
                quizId = await QuizDataService.AddQuizAsync(data);
            }
            else
            {
                await QuizDataService.UpdateQuizAsync(data);
                quizId = data.QuizID;
                // Xóa đáp án cũ
                await QuizDataService.DeleteQuizOptionsByQuizAsync(quizId);
            }

            // Lưu đáp án mới
            if (options != null)
            {
                for (int i = 0; i < options.Count; i++)
                {
                    var option = options[i];
                    if (!string.IsNullOrWhiteSpace(option.OptionText))
                    {
                        option.QuizID = quizId;
                        option.DisplayOrder = i + 1;
                        await QuizDataService.AddQuizOptionAsync(option);
                    }
                }
            }

            TempData["Success"] = data.QuizID == 0 ? "Bổ sung quiz thành công!" : "Cập nhật quiz thành công!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (await QuizDataService.IsQuizUsedAsync(id))
            {
                TempData["Error"] = "Không thể xóa câu hỏi này vì đã có ngưới làm!";
                return RedirectToAction("Index");
            }

            bool result = await QuizDataService.DeleteQuizAsync(id);
            if (result)
                TempData["Success"] = "Xóa quiz thành công!";
            else
                TempData["Error"] = "Xóa quiz thất bại!";

            return RedirectToAction("Index");
        }
    }
}
