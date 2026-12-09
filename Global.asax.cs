using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// "Người gác cổng" cho toàn bộ thư mục /Admin: chạy TRƯỚC khi bất kỳ trang Admin nào được xử lý,
        /// nên người chưa đăng nhập hoặc không phải Admin không thể chạy được code (kể cả Page_Load) của trang.
        /// </summary>
        protected void Application_PostAcquireRequestState(object sender, EventArgs e)
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null) return; // yêu cầu không dùng Session (ví dụ file tĩnh)

            string path = ctx.Request.AppRelativeCurrentExecutionFilePath ?? "";
            if (!path.StartsWith("~/Admin/", StringComparison.OrdinalIgnoreCase)) return;

            if (AuthHelper.IsAdmin(ctx.Session)) return; // Admin -> cho qua

            string url;
            if (AuthHelper.IsLoggedIn(ctx.Session))
            {
                // Đã đăng nhập nhưng chỉ là User thường
                url = "~/Login.aspx?denied=1";
            }
            else
            {
                // Chưa đăng nhập -> đăng nhập xong sẽ quay lại đúng trang đang cần
                url = "~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.RawUrl);
            }

            ctx.Response.Redirect(url, false);
            ctx.ApplicationInstance.CompleteRequest();
        }
    }
}
