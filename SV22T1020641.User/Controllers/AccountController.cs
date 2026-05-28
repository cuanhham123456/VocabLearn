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
    /// Controller tài khoản ngưới học
    /// </summary>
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

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
