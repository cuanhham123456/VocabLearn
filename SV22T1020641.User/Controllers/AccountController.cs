using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.DataLayers.SQLServer;
using SV22T1020641.Models.Partner;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller tài khoản người học
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserAccountRepository userAccountDB;

        public AccountController()
        {
            userAccountDB = new UserAccountRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Đăng nhập
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Xử lý đăng nhập
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Nhập email và mật khẩu");
                return View();
            }

            string hashedPassword = CryptHelper.HashMD5(password);

            var userAccount = await SecurityDataService.AuthorizeCustomerAsync(username, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Tên đăng nhập hoặc mật khẩu không đúng");
                return View();
            }

            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo
            };

            //Tạo ra giấy chứng nhận
            var principal = userData.CreatePrincipal();

            //Cấp giấy chứng nhận
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet, AllowAnonymous]
        public IActionResult Register() => View();

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> Register(
                string fullName,
                DateTime? birthDate,
                string email,
                string password,
                string confirmPassword,
                string? phone)
        {
            ViewBag.FullName = fullName;
            ViewBag.BirthDate = birthDate;
            ViewBag.Email = email;
            ViewBag.Phone = phone;
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(fullName))
                ModelState.AddModelError("fullName", "Vui lòng nhập họ tên");

            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("email", "Vui lòng nhập email");
            }
            else if (!await PartnerDataService.ValidateCustomerEmailAsync(email, 0))
            {
                ModelState.AddModelError("email", "Email này đã được sử dụng");
            }

            if (!string.IsNullOrWhiteSpace(phone))
            {
                var phoneRegex = @"^(0|\+84)[0-9]{9,10}$";

                if (!System.Text.RegularExpressions.Regex.IsMatch(phone, phoneRegex))
                {
                    ModelState.AddModelError("phone", "Số điện thoại không hợp lệ");
                }
            }

            if (string.IsNullOrWhiteSpace(password))
                ModelState.AddModelError("password", "Vui lòng nhập mật khẩu");

            if (password != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Xác nhận mật khẩu không khớp");

            if (!ModelState.IsValid)
                return View();

            var customer = new Customer
            {
                CustomerID = 0,
                FullName = fullName,
                BirthDate = birthDate,
                Phone = phone,
                Email = email,
                IsLocked = false
            };

            int newId = await PartnerDataService.AddCustomerAsync(customer);
            await SecurityDataService.CreateCustomerAccountAsync(email, CryptHelper.HashMD5(password));

            TempData["RegisterSuccess"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> ChangePassword()
        {
            if (Request.Method == "POST")
            {
                var oldPassword = Request.Form["oldPassword"].ToString();
                var newPassword = Request.Form["newPassword"].ToString();
                var confirmPassword = Request.Form["confirmPassword"].ToString();
                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(oldPassword))
                    ModelState.AddModelError("oldPassword", "Vui lòng nhập mật khẩu cũ");

                if (string.IsNullOrWhiteSpace(newPassword))
                    ModelState.AddModelError("newPassword", "Vui lòng nhập mật khẩu mới");

                if (string.IsNullOrWhiteSpace(confirmPassword))
                    ModelState.AddModelError("confirmPassword", "Vui lòng nhập mật khẩu xác nhận");

                if (newPassword != confirmPassword)
                    ModelState.AddModelError("confirmPassword", "Mật khẩu xác nhận không khớp");
                if (!ModelState.IsValid)
                    return View();

                // Lấy email của người dùng hiện tại từ thông tin đăng nhập
                var email = User.GetUserData()?.Email ?? "";
                if (string.IsNullOrWhiteSpace(email))
                    return RedirectToAction("Login");

                // Kiểm tra mật khẩu cũ
                var customer = await SecurityDataService.AuthorizeCustomerAsync(email, CryptHelper.HashMD5(oldPassword));
                if (customer == null)
                {
                    ModelState.AddModelError(nameof(oldPassword), "Mật khẩu cũ không đúng");
                    return View();
                }
                // Cập nhật mật khẩu mới
                var result = await SecurityDataService.ChangeCustomerPasswordAsync(email, CryptHelper.HashMD5(newPassword));
                if (!result)
                {
                    ModelState.AddModelError("", "Không thể đổi mật khẩu");
                    return View();
                }

                // Đăng xuất sau khi đổi mật khẩu
                await HttpContext.SignOutAsync();
                TempData["ChangePasswordSuccess"] = "Thay đổi mật khẩu thành công! Vui lòng đăng nhập lại.";
                return RedirectToAction("Login");
            }
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
