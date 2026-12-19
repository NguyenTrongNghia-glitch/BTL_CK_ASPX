using System;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    public partial class Register : System.Web.UI.Page
    {
        private static readonly Regex UsernameRx = new Regex(@"^[A-Za-z0-9_.]{3,50}$", RegexOptions.Compiled);
        private static readonly Regex EmailRx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        protected void Page_Load(object sender, EventArgs e)
        {
            // Đã đăng nhập thì không cần đăng ký nữa
            if (!IsPostBack && AuthHelper.IsLoggedIn(Session))
            {
                Response.Redirect(AuthHelper.HomeUrl(AuthHelper.CurrentRole(Session)), false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        /// <summary>Địa chỉ trang đăng nhập, giữ lại returnUrl (nếu hợp lệ).</summary>
        protected string LoginUrl
        {
            get { return "Login.aspx" + (ReturnSuffix() == "" ? "" : "?" + ReturnSuffix().Substring(1)); }
        }

        /// <summary>"&amp;returnUrl=..." nếu có returnUrl hợp lệ, ngược lại rỗng.</summary>
        private string ReturnSuffix()
        {
            string r = Request.QueryString["returnUrl"];
            return AuthHelper.IsSafeReturnUrl(r, AuthHelper.RoleUser)
                ? "&returnUrl=" + HttpUtility.UrlEncode(r) : "";
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = Regex.Replace(txtFullName.Text.Trim(), @"\s+", " ");
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = PhoneHelper.Normalize(txtPhone.Text);   // bỏ dấu cách/chấm, +84 -> 0
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            // ===== Kiểm tra dữ liệu (luôn kiểm tra ở server, không tin vào HTML5) =====
            if (fullName.Length < 2 || fullName.Length > 100)
            {
                ShowMsg("Họ và tên phải từ 2 đến 100 ký tự."); return;
            }
            if (!UsernameRx.IsMatch(username))
            {
                ShowMsg("Tên đăng nhập gồm 3-50 ký tự: chữ không dấu, số, dấu gạch dưới (_) hoặc dấu chấm (.)."); return;
            }
            if (email.Length > 100 || !EmailRx.IsMatch(email))
            {
                ShowMsg("Email không hợp lệ."); return;
            }
            if (!PhoneHelper.IsValid(phone))   // bắt buộc
            {
                ShowMsg(PhoneHelper.ErrorText); return;
            }
            if (password.Length < 6 || password.Length > 100)
            {
                ShowMsg("Mật khẩu phải từ 6 đến 100 ký tự."); return;
            }
            if (password != confirm)
            {
                ShowMsg("Mật khẩu nhập lại không khớp."); return;
            }

            using (var db = new PerfumeShopDBEntities())
            {
                if (db.Users.Any(u => u.Username == username))
                {
                    ShowMsg("Tên đăng nhập này đã được sử dụng."); return;
                }
                if (db.Users.Any(u => u.Email == email))
                {
                    ShowMsg("Email này đã được đăng ký."); return;
                }
                if (db.Users.Any(u => u.Phone == phone))
                {
                    ShowMsg("Số điện thoại này đã được đăng ký."); return;
                }

                // Vai trò luôn do server gán là "User" - tuyệt đối không nhận từ form
                var newUser = new PerfumeShop.User
                {
                    FullName = fullName,
                    Username = username,
                    Email = email,
                    Phone = phone,
                    PasswordHash = PasswordHelper.Hash(password),
                    Role = AuthHelper.RoleUser,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                try
                {
                    db.Users.Add(newUser);
                    db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // Ví dụ: hai người cùng đăng ký trùng tên đăng nhập/email trong cùng một lúc
                    ShowMsg("Không thể tạo tài khoản. Tên đăng nhập hoặc email có thể đã tồn tại, vui lòng thử lại.");
                    return;
                }
            }

            Response.Redirect("~/Login.aspx?registered=1" + ReturnSuffix(), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowMsg(string text)
        {
            litMsg.Text = "<div class='alert alert-danger' role='alert'>" + HttpUtility.HtmlEncode(text) + "</div>";
        }
    }
}
