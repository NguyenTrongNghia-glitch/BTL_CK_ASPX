using System;
using System.Web;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.SignOut(Session);

            // Xóa luôn cookie phiên để lần đăng nhập sau dùng phiên mới
            Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", "") { Expires = DateTime.Now.AddYears(-1) });

            Response.Redirect("~/Login.aspx?loggedout=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
