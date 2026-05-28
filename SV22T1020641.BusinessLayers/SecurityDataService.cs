using SV22T1020641.DataLayers.Interfaces;
using SV22T1020641.DataLayers.SQLServer;
using SV22T1020641.Models.Common;
using SV22T1020641.Models.Security;

namespace SV22T1020641.BusinessLayers
{
    /// <summary>
    /// Lớp cung cấp các chức năng liên quan đến bảo mật hệ thống
    /// (đăng nhập, đổi mật khẩu...)
    /// </summary>
    public static class SecurityDataService
    {
        private static readonly IUserAccountRepository accountDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static SecurityDataService()
        {
            accountDB = new UserAccountRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Kiểm tra đăng nhập
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns>
        /// Trả về thông tin tài khoản nhân viên nếu hợp lệ, ngược lại trả về null
        /// </returns>
        public static async Task<UserAccount?> AuthorizeEmployeeAsync(string userName, string password)
        {
            return await accountDB.AuthorizeEmployeeAsync(userName, password);
        }
        /// <summary>
        /// Trả về thông tin tài khoản khách hàng nếu hợp lệ, ngược lại trả về null
        /// </summary>
        public static async Task<UserAccount?> AuthorizeCustomerAsync(string userName, string password)
        {
            return await accountDB.AuthorizeCustomerAsync(userName, password);
        }
        /// <summary>
        /// Đổi mật khẩu
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static async Task<bool> ChangeEmployeePasswordAsync(string userName, string password)
        {
            // TODO: Có thể kiểm tra độ mạnh mật khẩu trước khi đổi
            return await accountDB.ChangeEmployeePasswordAsync(userName, password);
        }
        public static async Task<bool> ChangeCustomerPasswordAsync(string userName, string password)
        {
            // TODO: Có thể kiểm tra độ mạnh mật khẩu trước khi đổi
            return await accountDB.ChangeCustomerPasswordAsync(userName, password);
        }
        public static async Task<UserAccount?> GetEmployeeByEmailAsync(string email)
        {
            return await accountDB.GetByEmailAsync(email);
        }
        public static async Task<bool> UpdateEmployeeRoleAsync(string email, List<string> roles)
        {
            return await accountDB.UpdateRoleAsync(email, roles);
        }
        /// <summary>
        /// Tạo tài khoản cho khách hàng mới
        /// </summary>
        public static async Task CreateCustomerAccountAsync(string email, string password)
        {
            await accountDB.ChangeCustomerPasswordAsync(email, password);
        }
    }
}