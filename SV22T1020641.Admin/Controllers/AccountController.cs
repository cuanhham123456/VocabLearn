using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Security;
using System.Text.Json;

namespace SV22T1020641.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý tài khoản
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        /// <summary>
        /// Đăng nhập
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Nhập email và mật khẩu");
                return View();
            }

            string hashedPassword = CryptHelper.HashMD5(password);

            var userAccount = await SecurityDataService.AuthorizeEmployeeAsync(username, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Tên đăng nhập hoặc mật khẩu không đúng");
                return View();
            }

            //Tạo thông tin để ghi trên giấy chứng nhận
            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames.Split(",").Select(r => r.Trim()).ToList()
            };
            //Tạo ra giấy chứng nhận
            var principal = userData.CreatePrincipal();

            //Cấp giấy chứng nhận
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Đăng xuất
        /// </summary>
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }

        /// <summary>
        /// Trang hồ sơ
        /// </summary>
        public IActionResult Profile()
        {
            var userData = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userData))
                return RedirectToAction("Login");

            var userAccount = JsonSerializer.Deserialize<UserAccount>(userData);
            return View(userAccount);
        }

        /// <summary>
        /// Đổi mật khẩu
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ChangePassword()
        {
            if (Request.Method == "POST")
            {
                var oldPassword = Request.Form["oldPassword"].ToString();
                var newPassword = Request.Form["newPassword"].ToString();
                var confirmPassword = Request.Form["confirmPassword"].ToString();

                // Kiểm tra tính hợp lệ của thông tin nhập vào
                if (string.IsNullOrWhiteSpace(oldPassword))
                    ModelState.AddModelError(nameof(oldPassword), "Vui lòng nhập mật khẩu cũ");

                if (string.IsNullOrWhiteSpace(newPassword))
                    ModelState.AddModelError(nameof(newPassword), "Vui lòng nhập mật khẩu mới");

                if (string.IsNullOrWhiteSpace(confirmPassword))
                    ModelState.AddModelError(nameof(confirmPassword), "Vui lòng nhập mật khẩu xác nhận");

                if (newPassword != confirmPassword)
                    ModelState.AddModelError("Error", "Mật khẩu mới không khớp hoặc mật khẩu cũ không đúng!!");

                if (!ModelState.IsValid)
                    return View();

                // Lấy email của người dùng hiện tại từ thông tin đăng nhập
                var email = User.GetUserData()?.Email ?? "";
                if (string.IsNullOrWhiteSpace(email))
                    return RedirectToAction("Login");

                // Kiểm tra mật khẩu cũ
                var employee = await SecurityDataService.AuthorizeEmployeeAsync(email, CryptHelper.HashMD5(oldPassword));
                if (employee == null)
                {
                    ModelState.AddModelError("Error", "Mật khẩu mới không khớp hoặc mật khẩu cũ không đúng");
                    return View();
                }

                // Cập nhật mật khẩu mới
                var result = await SecurityDataService.ChangeEmployeePasswordAsync(email, CryptHelper.HashMD5(newPassword));
                if (!result)
                {
                    ModelState.AddModelError("Error", "Lỗi hệ thống Không thể đổi mật khẩu, vui lòng thử lại sau");
                    return View();
                }

                // Đăng xuất sau khi đổi mật khẩu
                await HttpContext.SignOutAsync();
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
