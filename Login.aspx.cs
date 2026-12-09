using System;
using System.Linq;
using System.Web;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            // Đang đăng nhập bằng tài khoản thường mà vào khu vực /Admin -> hiện thông báo, cho phép đăng nhập lại bằng Admin
            if (Request.QueryString["denied"] == "1")
            {
                ShowMsg("warning", "Tài khoản của bạn không có quyền truy cập khu vực quản trị. Hãy đăng nhập bằng tài khoản quản trị viên.");
                return;
            }

            // Đã đăng nhập rồi thì không cần hiện form nữa
            if (AuthHelper.IsLoggedIn(Session))
            {
                RedirectAfterLogin(AuthHelper.CurrentRole(Session));
                return;
            }

            if (Request.QueryString["registered"] == "1")
            {
                ShowMsg("success", "Đăng ký thành công! Hãy đăng nhập để tiếp tục.");
            }
            else if (Request.QueryString["loggedout"] == "1")
            {
                ShowMsg("info", "Bạn đã đăng xuất.");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text; // không Trim: khoảng trắng cũng là một phần của mật khẩu

            if (username == "" || password == "")
            {
                ShowMsg("danger", "Vui lòng nhập tên đăng nhập và mật khẩu.");
                return;
            }

            using (var db = new PerfumeShopDBEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Username == username);

                // Cùng một thông báo cho "sai tên" và "sai mật khẩu" để không lộ tài khoản nào tồn tại
                if (user == null || !PasswordHelper.Verify(password, user.PasswordHash))
                {
                    ShowMsg("danger", "Tên đăng nhập hoặc mật khẩu không đúng.");
                    return;
                }

                if (!user.IsActive)
                {
                    ShowMsg("danger", "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ cửa hàng.");
                    return;
                }

                AuthHelper.SignIn(Session, user);
                RedirectAfterLogin(user.Role);
            }
        }

        /// <summary>Admin -> /Admin/Default.aspx, User -> ~/Default.aspx (hoặc quay lại trang đang xem nếu hợp lệ).</summary>
        private void RedirectAfterLogin(string role)
        {
            string target = Request.QueryString["returnUrl"];
            if (!AuthHelper.IsSafeReturnUrl(target, role))
            {
                target = AuthHelper.HomeUrl(role);
            }

            Response.Redirect(target, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowMsg(string type, string text)
        {
            litMsg.Text = "<div class='alert alert-" + type + "' role='alert'>" + HttpUtility.HtmlEncode(text) + "</div>";
        }
    }
}
