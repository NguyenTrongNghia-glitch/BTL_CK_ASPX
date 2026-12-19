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
            else if (!string.IsNullOrEmpty(Request.QueryString["returnUrl"]))
            {
                // Khách bị chuyển từ trang mua hàng / giỏ hàng (hoặc khu vực quản trị) sang đây
                string back = Request.QueryString["returnUrl"].ToLowerInvariant();
                if (back.Contains("/admin"))
                    ShowMsg("info", "Vui lòng đăng nhập bằng tài khoản quản trị viên để vào trang quản trị.");
                else
                    ShowMsg("info", "Vui lòng đăng nhập hoặc đăng ký tài khoản để tiếp tục mua hàng.");
            }
        }

        /// <summary>Liên kết sang trang đăng ký, giữ lại returnUrl (nếu hợp lệ) để sau khi đăng ký/đăng nhập quay lại đúng trang đang xem.</summary>
        protected string RegisterUrl
        {
            get
            {
                string r = Request.QueryString["returnUrl"];
                return "Register.aspx" + (AuthHelper.IsSafeReturnUrl(r, AuthHelper.RoleUser)
                    ? "?returnUrl=" + HttpUtility.UrlEncode(r) : "");
            }
        }

        /// <summary>
        /// Nút "Bỏ qua": nếu khách bị chuyển sang đây từ một trang sản phẩm thì quay lại đúng sản phẩm đó,
        /// còn lại (giỏ hàng, khu quản trị...) thì về trang chủ để khỏi bị chuyển ngược lại trang đăng nhập.
        /// </summary>
        protected string SkipUrl
        {
            get
            {
                string r = Request.QueryString["returnUrl"];
                if (AuthHelper.IsSafeReturnUrl(r, AuthHelper.RoleUser)
                    && r.IndexOf("/ProductDetail.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return HttpUtility.HtmlAttributeEncode(ResolveUrl(r));
                }
                return ResolveUrl("~/Default.aspx");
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
