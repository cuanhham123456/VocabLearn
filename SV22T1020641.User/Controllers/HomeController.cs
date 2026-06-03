using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller trang chủ người học
    /// </summary>
    [Authorize]
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            var categories = await VocabularyDataService.GetActiveCategoriesAsync();
            return View(categories);
        }
    }
}
