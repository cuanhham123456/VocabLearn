using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.Models.Partner;
using SV22T1020641.User.AppCodes;

namespace SV22T1020641.User.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        /// <summary>
        /// Hiển thị thông tin cá nhân của khách hàng
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index()
        {
            var userData = User.GetUserData();
            if (userData == null) return RedirectToAction("Login", "Account");

            if (!int.TryParse(userData.UserId, out int id)) return RedirectToAction("Login", "Account");
            var customer = await PartnerDataService.GetCustomerAsync(id);
            if (customer == null) return RedirectToAction("Login", "Account");

            return View(customer);
        }
        /// <summary>
        /// Lưu thông tin cá nhân của khách hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SaveData(Customer data)
        {
            var userData = User.GetUserData();
            if (userData == null) return RedirectToAction("Login", "Account");
            if (!int.TryParse(userData.UserId, out int id)) return RedirectToAction("Login", "Account");

            data.CustomerID = id;
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(data.FullName))
                ModelState.AddModelError("FullName", "Tên không được để trống");

            if (!data.BirthDate.HasValue)
                data.BirthDate = null;

            if (string.IsNullOrWhiteSpace(data.Phone)) data.Phone = "";

            await PartnerDataService.UpdateCustomerAsync(data);
            TempData["SaveSuccess"] = "Cập nhật thông tin thành công";
            return RedirectToAction("Index");
        }
    }
}