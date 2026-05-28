using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SV22T1020641.User.Controllers
{
    /// <summary>
    /// Controller cơ sở
    /// </summary>
    public abstract class BaseController : Controller
    {
        /// <summary>
        /// Thông tin người dùng đăng nhập
        /// </summary>
        protected WebUserData? UserData
        {
            get
            {
                return User.GetUserData();
            }
        }

        /// <summary>
        /// ID khách hàng hiện tại
        /// </summary>
        protected int CustomerId
        {
            get
            {
                if (UserData == null)
                    return 0;

                return int.TryParse(UserData.UserId, out int id)
                    ? id
                    : 0;
            }
        }

        /// <summary>
        /// Kiểm tra đã đăng nhập chưa
        /// </summary>
        protected bool IsLogin
        {
            get
            {
                return UserData != null;
            }
        }

        /// <summary>
        /// Thực thi trước Action
        /// </summary>
        /// <param name="context"></param>
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (UserData != null)
            {
                ViewBag.UserData = UserData;
                ViewBag.UserId = UserData.UserId;
                ViewBag.UserName = UserData.UserName;
                ViewBag.DisplayName = UserData.DisplayName;
                ViewBag.Email = UserData.Email;
                ViewBag.Photo = UserData.Photo;
                ViewBag.Roles = UserData.Roles;
                ViewBag.CustomerId = CustomerId;
            }

            base.OnActionExecuting(context);
        }
    }
}