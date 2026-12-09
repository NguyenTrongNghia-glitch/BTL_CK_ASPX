using System;
using System.Web.UI;
using PerfumeShop.Helpers;

namespace PerfumeShop.Admin
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Lớp bảo vệ thứ hai (lớp chính nằm ở Global.asax.cs -> Application_PostAcquireRequestState)
            if (!AuthHelper.IsAdmin(Session))
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            litAdminName.Text = Server.HtmlEncode(Convert.ToString(Session["FullName"] ?? "Quản trị viên"));
        }

        /// <summary>Trả về "active" nếu trang hiện tại trùng tên file menu.</summary>
        protected string Active(string pageName)
        {
            string path = Request.Url.AbsolutePath;
            return path.EndsWith("/" + pageName, StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }
    }
}
