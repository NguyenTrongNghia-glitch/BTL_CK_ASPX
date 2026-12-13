using System;
using System.Globalization;
using System.Web;
using System.Web.SessionState;
using PerfumeShop.Helpers;

namespace PerfumeShop.Admin
{
    /// <summary>
    /// Xuất báo cáo doanh thu: Admin/RevenueExport.ashx?from=yyyy-MM-dd&amp;to=yyyy-MM-dd&amp;group=day|month&amp;format=pdf|xlsx
    /// Chỉ Admin mới dùng được (Global.asax.cs đã chặn cả thư mục /Admin, ở đây kiểm tra thêm một lần nữa).
    /// </summary>
    public class RevenueExport : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            var resp = context.Response;

            if (!AuthHelper.IsAdmin(context.Session))
            {
                Fail(resp, 403, "Bạn không có quyền thực hiện thao tác này.");
                return;
            }

            DateTime from, to;
            string fmt = "yyyy-MM-dd";
            if (!DateTime.TryParseExact(context.Request.QueryString["from"], fmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out from) ||
                !DateTime.TryParseExact(context.Request.QueryString["to"], fmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out to))
            {
                Fail(resp, 400, "Khoảng thời gian không hợp lệ.");
                return;
            }

            bool byMonth = (context.Request.QueryString["group"] ?? "day").ToLowerInvariant() == "month";
            string format = (context.Request.QueryString["format"] ?? "pdf").Trim().ToLowerInvariant();

            string error = RevenueHelper.Validate(from, to, byMonth);
            if (error != null) { Fail(resp, 400, error); return; }

            var report = RevenueHelper.Build(from, to, byMonth);

            byte[] bytes;
            string mime, ext;
            if (format == "pdf")
            {
                bytes = RevenueHelper.BuildPdf(report);
                mime = "application/pdf";
                ext = "pdf";
            }
            else if (format == "xlsx" || format == "excel")
            {
                bytes = RevenueHelper.BuildExcel(report);
                mime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                ext = "xlsx";
            }
            else
            {
                Fail(resp, 400, "Định dạng không hợp lệ (chỉ hỗ trợ pdf hoặc xlsx).");
                return;
            }

            resp.Clear();
            resp.Cache.SetCacheability(HttpCacheability.NoCache);
            resp.ContentType = mime;
            resp.AddHeader("Content-Disposition", "attachment; filename=\"" + RevenueHelper.FileName(report, ext) + "\"");
            resp.AddHeader("Content-Length", bytes.Length.ToString());
            resp.BinaryWrite(bytes);
            context.ApplicationInstance.CompleteRequest();
        }

        private static void Fail(HttpResponse resp, int status, string message)
        {
            resp.Clear();
            resp.StatusCode = status;
            resp.ContentType = "text/plain; charset=utf-8";
            resp.Write(message);
            resp.End();
        }
    }
}
