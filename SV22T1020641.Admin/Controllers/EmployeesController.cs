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
    public class EmployeesController : Controller
    {
        [Authorize(Roles = $"{WebUserRoles.Administrator}")]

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
    }
}
