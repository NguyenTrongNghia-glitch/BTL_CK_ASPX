using System;
using System.Web.UI;

namespace PerfumeShop.Admin
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO: bật đoạn này khi bạn đã làm xong trang đăng nhập
            // if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            // {
            //     Response.Redirect("~/Login.aspx");
            //     return;
            // }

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
