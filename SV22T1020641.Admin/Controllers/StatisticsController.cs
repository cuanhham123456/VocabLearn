using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;

namespace SV22T1020641.Admin.Controllers
{
    /// <summary>
    /// Controller thống kê
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.DataManager},{WebUserRoles.Administrator}")]
    public class StatisticsController : Controller
    {
        public async Task<IActionResult> Index()
        {
            var stats = await StatisticsDataService.GetAdminStatisticsAsync();
            return View(stats);
        }
    }
}
