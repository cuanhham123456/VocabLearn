using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Partner;

namespace SV22T1020641.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý khách hàng
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.DataManager},{WebUserRoles.Administrator}")]
    public class CustomersController : Controller
    {
        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 15,
                SearchValue = searchValue
            };

            var data = await CommonDataService.ListCustomersAsync(input);
            return View(data);
        }

        public async Task<IActionResult> Edit(int id = 0)
        {
            var model = id == 0
                ? new Customer()
                : await CommonDataService.GetCustomerAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Customer data)
        {
            if (string.IsNullOrWhiteSpace(data.FullName))
            {
                ModelState.AddModelError(nameof(data.FullName), "Tên không được để trống");
                return View("Edit", data);
            }

            if (string.IsNullOrWhiteSpace(data.Email))
            {
                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
                return View("Edit", data);
            }

            if (data.CustomerID == 0)
            {
                int id = await CommonDataService.AddCustomerAsync(data);
                TempData["Success"] = "Bổ sung khách hàng thành công!";
            }
            else
            {
                bool result = await CommonDataService.UpdateCustomerAsync(data);
                TempData["Success"] = "Cập nhật khách hàng thành công!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var customer = await CommonDataService.GetCustomerAsync(id);
            if (customer != null)
            {
                customer.IsLocked = !customer.IsLocked;
                await CommonDataService.UpdateCustomerAsync(customer);
                TempData["Success"] = customer.IsLocked ? "Đã khóa tài khoản!" : "Đã mở khóa tài khoản!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (await CommonDataService.IsCustomerUsedAsync(id))
            {
                TempData["Error"] = "Không thể xóa khách hàng này vì có dữ liệu học tập!";
                return RedirectToAction("Index");
            }

            bool result = await CommonDataService.DeleteCustomerAsync(id);
            if (result)
                TempData["Success"] = "Xóa khách hàng thành công!";
            else
                TempData["Error"] = "Xóa khách hàng thất bại!";

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ChangePassword(int id)
        {
            if (Request.Method == "POST")
            {
                var newPassword = Request.Form["newPassword"].ToString();
                var confirmPassword = Request.Form["confirmPassword"].ToString();

                var modelPost = await PartnerDataService.GetCustomerAsync(id);
                if (modelPost == null)
                {
                    return RedirectToAction("Index");
                }
                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    ModelState.AddModelError(nameof(newPassword), "Vui lòng nhập mật khẩu mới");
                }

                if (string.IsNullOrWhiteSpace(confirmPassword))
                {
                    ModelState.AddModelError(nameof(confirmPassword), "Vui lòng nhập lại mật khẩu mới");
                }

                if (newPassword != confirmPassword)
                {
                    ModelState.AddModelError(nameof(confirmPassword), "Xác nhận mật khẩu không khớp");
                }

                if (!ModelState.IsValid)
                {
                    return View(modelPost);
                }

                string hashedPassword = CryptHelper.HashMD5(newPassword);

                await SecurityDataService.ChangeCustomerPasswordAsync(modelPost.Email, hashedPassword);

                return RedirectToAction("Index");
            }

            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}
