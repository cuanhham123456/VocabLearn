using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020641.BusinessLayers;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.HR;
using SV22T1020641.Models.Partner;

namespace SV22T1020641.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý khách hàng
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator}")]
    public class EmployeesController : Controller
    {
        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = 15,
                SearchValue = searchValue
            };

            var data = await CommonDataService.ListEmployeesAsync(input);
            return View(data);
        }

        public async Task<IActionResult> Edit(int id = 0)
        {
            var model = id == 0
                ? new Employee()
                : await CommonDataService.GetEmployeeAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Employee data)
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

            if (data.EmployeeID == 0)
            {
                int id = await CommonDataService.AddEmployeeAsync(data);
                TempData["Success"] = "Bổ sung nhân viên thành công!";
            }
            else
            {
                bool result = await CommonDataService.UpdateEmployeeAsync(data);
                TempData["Success"] = "Cập nhật nhân viên thành công!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var employee = await CommonDataService.GetEmployeeAsync(id);
            if (employee != null)
            {
                employee.IsWorking = !employee.IsWorking;
                await CommonDataService.UpdateEmployeeAsync(employee);
                TempData["Success"] = employee.IsWorking ? "Đang làm" : "Đã nghỉ việc!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (await CommonDataService.IsEmployeeUsedAsync(id))
            {
                TempData["Error"] = "Không thể xóa nhân viên này vì có dữ liệu học tập!";
                return RedirectToAction("Index");
            }

            bool result = await CommonDataService.DeleteEmployeeAsync(id);
            if (result)
                TempData["Success"] = "Xóa nhân viên thành công!";
            else
                TempData["Error"] = "Xóa nhân viên thất bại!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ChangeRole(int id)
        {
            if (Request.Method == "POST")
            {
                var roles = Request.Form["roles"]
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x!.Trim().ToLower())
                    .ToList();

                var modelPost = await CommonDataService.GetEmployeeAsync(id);
                if (modelPost == null)
                {
                    return RedirectToAction("Index");
                }

                await SecurityDataService.UpdateEmployeeRoleAsync(modelPost.Email, roles);

                return RedirectToAction("Index");
            }

            var model = await CommonDataService.GetEmployeeAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }

            var userAccount = await SecurityDataService.GetEmployeeByEmailAsync(model.Email);

            ViewBag.Roles = userAccount?.RoleNames?
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToLower())
                .ToList() ?? new List<string>();

            return View(model);
        }

        public async Task<IActionResult> ChangePassword(int id)
        {
            if (Request.Method == "POST")
            {
                var newPassword = Request.Form["newPassword"].ToString();
                var confirmPassword = Request.Form["confirmPassword"].ToString();

                var modelPost = await CommonDataService.GetEmployeeAsync(id);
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

                await SecurityDataService.ChangeEmployeePasswordAsync(modelPost.Email, hashedPassword);

                return RedirectToAction("Index");
            }

            var model = await CommonDataService.GetEmployeeAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}
