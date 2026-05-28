using SV22T1020641.Models.Security;

namespace SV22T1020641.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu liên quan đến tài khoản
    /// </summary>
    public interface IUserAccountRepository
    {
        /// <summary>
        /// Kiểm tra xem tên đăng nhập và mật khẩu của nhân viên có hợp lệ không
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns>
        /// Trả về thông tin của tài khoản nếu thông tin đăng nhập hợp lệ,
        /// ngược lại trả về null
        /// </returns>
        Task<UserAccount?> AuthorizeEmployeeAsync(string userName, string password);

        /// <summary>
        /// Kiểm tra xem tên đăng nhập và mật khẩu của khách hàng có hợp lệ không
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns>
        /// Trả về thông tin của tài khoản nếu thông tin đăng nhập hợp lệ,
        /// ngược lại trả về null
        /// </returns>
        Task<UserAccount?> AuthorizeCustomerAsync(string userName, string password);

        /// <summary>
        /// Đổi mật khẩu của tài khoản nhân viên
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        Task<bool> ChangeEmployeePasswordAsync(string userName, string password);

        /// <summary>
        /// Đổi mật khẩu của tài khoản khách hàng
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        Task<bool> ChangeCustomerPasswordAsync(string userName, string password);

        /// <summary>
        /// Lấy thông tin tài khoản dựa vào email
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        Task<UserAccount?> GetByEmailAsync(string email);

        /// <summary>
        /// Cập nhật vai trò của một tài khoản dựa vào email
        /// </summary>
        /// <param name="email"></param>
        /// <param name="roles"></param>
        /// <returns></returns>
        Task<bool> UpdateRoleAsync(string email, List<string> roles);
    }
}
