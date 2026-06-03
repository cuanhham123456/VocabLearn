using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Learning;
using SV22T1020641.Models.Vocabulary;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller làm Quiz trắc nghiệm
    /// </summary>
    [Authorize]
    public class QuizController : BaseController
    {
        // System placeholder VocabularyID for quiz history entries
        private const int QUIZ_HISTORY_VOCABULARY_ID = 1;

        public async Task<IActionResult> Index(int categoryId = 0, int difficultyLevel = 0, int count = 10)
        {
            var categories = await VocabularyDataService.GetActiveCategoriesAsync();
            ViewBag.Categories = categories;
            ViewBag.CategoryID = categoryId;
            ViewBag.DifficultyLevel = difficultyLevel;
            ViewBag.Count = count;

            List<Quiz> quizzes;
            if (categoryId > 0)
                quizzes = await QuizDataService.GetQuizzesByCategoryAsync(categoryId, count);
            else
                quizzes = await QuizDataService.GetRandomQuizzesAsync(count, difficultyLevel);

            // Load đáp án cho mỗi câu hỏi
            foreach (var quiz in quizzes)
            {
                quiz.Options = await QuizDataService.GetQuizOptionsAsync(quiz.QuizID);
            }

            return View(quizzes);
        }

        /// <summary>
        /// Nộp kết quả quiz
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Submit([FromBody] List<QuizAnswer> answers)
        {
            var customerId = CustomerId;
            if (customerId == 0)
                return RedirectToAction("Login", "Account");

            int correctCount = 0;
            int totalCount = answers?.Count ?? 0;

            if (answers != null)
            {
                foreach (var answer in answers)
                {
                    var correctOption = await QuizDataService.GetCorrectOptionAsync(answer.QuizId);
                    bool isCorrect = correctOption != null && correctOption.OptionID == answer.SelectedOptionId;

                    if (isCorrect) correctCount++;

                    await QuizDataService.SaveQuizResultAsync(new QuizResult
                    {
                        CustomerID = customerId,
                        QuizID = answer.QuizId,
                        SelectedOptionID = answer.SelectedOptionId,
                        IsCorrect = isCorrect,
                        TimeTaken = answer.TimeTaken
                    });

                    // Update learning progress only for correct answers and when quiz relates to a vocabulary
                    if (isCorrect)
                    {
                        var quiz = await QuizDataService.GetQuizAsync(answer.QuizId);
                        if (quiz?.VocabularyID != null && quiz.VocabularyID > 0)
                        {
                            await UpdateProgressForVocabularyAsync(customerId, quiz.VocabularyID.Value);
                        }
                    }
                }
            }

            await LearningDataService.AddHistoryAsync(new LearningHistory
            {
                CustomerID = customerId,
                VocabularyID = QUIZ_HISTORY_VOCABULARY_ID,
                ActivityType = "quiz",
                Detail = $"Làm quiz: {correctCount}/{totalCount} câu đúng",
                Score = correctCount
            });

            // Return JSON khi là AJAX request
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new
                {
                    success = true,
                    correctCount = correctCount,
                    totalCount = totalCount,
                    percentage = totalCount > 0 ? Math.Round((double)correctCount / totalCount * 100, 1) : 0,
                    message = $"Kết quả: {correctCount}/{totalCount} câu đúng"
                });
            }

            TempData["Success"] = $"Kết quả: {correctCount}/{totalCount} câu đúng ({(totalCount > 0 ? Math.Round((double)correctCount / totalCount * 100, 1) : 0)}%)";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Update or create LearningProgress for a vocabulary when the user answers correctly.
        /// Does nothing if the vocab is already mastered.
        /// </summary>
        private static async Task UpdateProgressForVocabularyAsync(int customerId, int vocabularyId)
        {
            // Get existing progress
            var progress = await LearningDataService.GetProgressAsync(customerId, vocabularyId);

            if (progress != null)
            {
                // Skip update when already mastered
                if (progress.IsMastered)
                    return;

                progress.ReviewCount++;
                progress.CorrectCount++;
                progress.LastReviewedAt = DateTime.Now;
                // Simple next-review policy — change to SR algorithm if needed
                progress.NextReviewAt = DateTime.Now.AddDays(1);
                progress.UpdatedAt = DateTime.Now;

                await LearningDataService.SaveProgressAsync(progress);
            }
            else
            {
                // Create new progress entry for the vocabulary
                var newProgress = new LearningProgress
                {
                    CustomerID = customerId,
                    VocabularyID = vocabularyId,
                    DifficultyLevel = 0,
                    ReviewCount = 1,
                    CorrectCount = 1,
                    WrongCount = 0,
                    LastReviewedAt = DateTime.Now,
                    NextReviewAt = DateTime.Now.AddDays(1),
                    IsMastered = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                await LearningDataService.SaveProgressAsync(newProgress);
            }
        }
    }

    /// <summary>
    /// Model đáp án quiz từ form
    /// </summary>
    public class QuizAnswer
    {
        public int QuizId { get; set; }
        public int SelectedOptionId { get; set; }
        public int TimeTaken { get; set; }
    }
}
