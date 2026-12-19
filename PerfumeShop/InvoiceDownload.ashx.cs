using System;
using System.Web;
using System.Web.SessionState;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    /// <summary>
    /// Tải hóa đơn: InvoiceDownload.ashx?id=&lt;mã đơn&gt;&amp;format=pdf|xlsx
    /// Chỉ chủ đơn hàng (đang đăng nhập) mới tải được, và chỉ với đơn chưa bị hủy (Chờ xác nhận, Đang giao, Đã giao thành công, Hoàn thành).
    /// </summary>
    public class InvoiceDownload : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            var resp = context.Response;

            if (!AuthHelper.IsLoggedIn(context.Session))
            {
                resp.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode("~/MyAccount.aspx"), false);
                context.ApplicationInstance.CompleteRequest();
                return;
            }

            int id;
            int.TryParse(context.Request.QueryString["id"], out id);
            string format = (context.Request.QueryString["format"] ?? "pdf").Trim().ToLowerInvariant();

            // Lọc theo UserId trong Load(): không tải được hóa đơn của người khác
            var data = id > 0 ? InvoiceHelper.Load(id, ShopHelper.CurrentUserId(context.Session)) : null;
            if (data == null) { Fail(resp, 404, "Không tìm thấy đơn hàng."); return; }
            if (!InvoiceHelper.CanInvoice(data.Status)) { Fail(resp, 400, "Đơn hàng này không có hóa đơn."); return; }

            byte[] bytes;
            string mime, ext;

            if (format == "pdf")
            {
                bytes = InvoiceHelper.BuildPdf(data);
                mime = "application/pdf";
                ext = "pdf";
            }
            else if (format == "xlsx" || format == "excel")
            {
                bytes = InvoiceHelper.BuildExcel(data);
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
            resp.AddHeader("Content-Disposition", "attachment; filename=\"" + InvoiceHelper.FileName(data, ext) + "\"");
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
