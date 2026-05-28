using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.DataLayers.SQLServer;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.HR;
using SV22T1020641.Models.Partner;

namespace SV22T1020641.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu chung (Nhân viên, Khách hàng)
    /// </summary>
    public static class CommonDataService
    {
        private static readonly IGenericRepository<Employee> employeeDB;
        private static readonly IGenericRepository<Customer> customerDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static CommonDataService()
        {
            employeeDB = new EmployeeRepository(Configuration.ConnectionString);
            customerDB = new CustomerRepository(Configuration.ConnectionString);
        }

        #region Employee

        /// <summary>
        /// Tìm kiếm và lấy danh sách nhân viên dưới dạng phân trang.
        /// </summary>
        public static async Task<PagedResult<Employee>> ListEmployeesAsync(PaginationSearchInput input)
        {
            return await employeeDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một nhân viên.
        /// </summary>
        public static async Task<Employee?> GetEmployeeAsync(int employeeID)
        {
            return await employeeDB.GetAsync(employeeID);
        }

        /// <summary>
        /// Bổ sung nhân viên mới.
        /// </summary>
        public static async Task<int> AddEmployeeAsync(Employee data)
        {
            return await employeeDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật thông tin nhân viên.
        /// </summary>
        public static async Task<bool> UpdateEmployeeAsync(Employee data)
        {
            return await employeeDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa nhân viên.
        /// </summary>
        public static async Task<bool> DeleteEmployeeAsync(int employeeID)
        {
            return await employeeDB.DeleteAsync(employeeID);
        }

        /// <summary>
        /// Kiểm tra nhân viên có dữ liệu liên quan.
        /// </summary>
        public static async Task<bool> IsEmployeeUsedAsync(int employeeID)
        {
            return await employeeDB.IsUsedAsync(employeeID);
        }

        #endregion

        #region Customer

        /// <summary>
        /// Tìm kiếm và lấy danh sách khách hàng dưới dạng phân trang.
        /// </summary>
        public static async Task<PagedResult<Customer>> ListCustomersAsync(PaginationSearchInput input)
        {
            return await customerDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một khách hàng.
        /// </summary>
        public static async Task<Customer?> GetCustomerAsync(int customerID)
        {
            return await customerDB.GetAsync(customerID);
        }

        /// <summary>
        /// Bổ sung khách hàng mới.
        /// </summary>
        public static async Task<int> AddCustomerAsync(Customer data)
        {
            return await customerDB.AddAsync(data);
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng.
        /// </summary>
        public static async Task<bool> UpdateCustomerAsync(Customer data)
        {
            return await customerDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa khách hàng.
        /// </summary>
        public static async Task<bool> DeleteCustomerAsync(int customerID)
        {
            return await customerDB.DeleteAsync(customerID);
        }

        /// <summary>
        /// Kiểm tra khách hàng có dữ liệu liên quan.
        /// </summary>
        public static async Task<bool> IsCustomerUsedAsync(int customerID)
        {
            return await customerDB.IsUsedAsync(customerID);
        }

        #endregion
    }
}
