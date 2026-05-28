using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller trang chủ ngưới học
    /// </summary>
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            var categories = await VocabularyDataService.GetActiveCategoriesAsync();
            return View(categories);
        }
    }
}
