using System;
using System.Web;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    /// <summary>Trang chủ TẠM để thử đăng nhập. Hãy thay bằng trang bán hàng thật.</summary>
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (AuthHelper.IsLoggedIn(Session))
            {
                string name = HttpUtility.HtmlEncode(Convert.ToString(Session["FullName"]));
                string html = "<p class='lead'>Xin chào, <strong>" + name + "</strong>!</p>";

                if (AuthHelper.IsAdmin(Session))
                {
                    html += "<a class='btn btn-dark me-2' href='" + ResolveUrl("~/Admin/Default.aspx") + "'>Trang quản trị</a>";
                }
                html += "<a class='btn btn-outline-secondary' href='" + ResolveUrl("~/Logout.aspx") + "'>Đăng xuất</a>";

                litBody.Text = html;
            }
            else
            {
                litBody.Text =
                    "<p class='text-muted'>Bạn chưa đăng nhập.</p>" +
                    "<a class='btn btn-dark me-2' href='" + ResolveUrl("~/Login.aspx") + "'>Đăng nhập</a>" +
                    "<a class='btn btn-outline-secondary' href='" + ResolveUrl("~/Register.aspx") + "'>Đăng ký</a>";
            }
        }
    }
}
