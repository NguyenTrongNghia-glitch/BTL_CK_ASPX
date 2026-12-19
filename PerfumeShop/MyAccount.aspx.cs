using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    /// <summary>
    /// Trang cá nhân: sửa tên / email / số điện thoại và xem lịch sử mua hàng (lọc theo ngày đặt).
    /// Đơn "Chờ xác nhận" có thể gửi yêu cầu hủy (chuyển sang "Yêu cầu hủy", admin đồng ý hoặc từ chối ở Admin/Orders.aspx).
    /// Đơn "Đang giao" có nút "Đã nhận hàng" (chuyển sang "Đã giao thành công"). Từ "Đang giao" trở đi không còn nút hủy.
    /// </summary>
    public partial class MyAccount : System.Web.UI.Page
    {
        // Trạng thái đơn hàng được định nghĩa tại ShopHelper (một nơi duy nhất)
        private const string ST_PENDING = ShopHelper.ST_PENDING;
        private const string ST_CANCEL_REQ = ShopHelper.ST_CANCEL_REQ;
        private const string ST_SHIPPING = ShopHelper.ST_SHIPPING;
        private const string ST_DELIVERED = ShopHelper.ST_DELIVERED;
        private const string ST_COMPLETED = ShopHelper.ST_COMPLETED;
        private const string ST_CANCELLED = ShopHelper.ST_CANCELLED;

        private const string DateFmt = "yyyy-MM-dd";

        private static bool TryDate(string s, out DateTime d)
        {
            return DateTime.TryParseExact((s ?? "").Trim(), DateFmt, System.Globalization.CultureInfo.InvariantCulture,
                                          System.Globalization.DateTimeStyles.None, out d);
        }

        private const int PageSize = 2;

        private static readonly Regex EmailRx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        /// <summary>Một đơn hàng trong lịch sử (public để Repeater đọc được bằng Eval).</summary>
        public sealed class OrderRow
        {
            public int OrderId { get; set; }
            public string DateText { get; set; }
            public string Status { get; set; }
            public string BadgeClass { get; set; }
            public string ItemsHtml { get; set; }
            public string Receiver { get; set; }
            public string PaymentText { get; set; }
            public string TotalText { get; set; }
            public string NoteHtml { get; set; }
            public bool CanRequestCancel { get; set; }
            public bool CanConfirmReceived { get; set; }
            public string InvoiceHtml { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.IsLoggedIn(Session))
            {
                Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode("~/MyAccount.aspx"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // Admin không mua hàng -> ẩn lịch sử mua hàng
            pnlHistory.Visible = !AuthHelper.IsAdmin(Session);

            if (!IsPostBack)
            {
                LoadProfile();

                // Giữ lại bộ lọc ngày khi chuyển trang / tải lại
                DateTime df, dt;
                if (TryDate(Request.QueryString["from"], out df)) txtFrom.Text = df.ToString(DateFmt);
                if (TryDate(Request.QueryString["to"], out dt)) txtTo.Text = dt.ToString(DateFmt);

                LoadOrders();

                if (Request.QueryString["saved"] == "1") ShowMsg("success", "Đã cập nhật thông tin cá nhân.");
                if (Request.QueryString["cancel"] == "1") ShowMsg("success", "Đã gửi yêu cầu hủy. Cửa hàng sẽ xử lý sớm nhất có thể.");
                if (Request.QueryString["received"] == "1") ShowMsg("success", "Cảm ơn bạn! Đã ghi nhận bạn nhận được hàng. Cửa hàng sẽ xác nhận thanh toán.");
            }
        }

        // =====================================================================
        //  THÔNG TIN CÁ NHÂN
        // =====================================================================

        private void LoadProfile()
        {
            int uid = ShopHelper.CurrentUserId(Session);
            using (var db = new PerfumeShopDBEntities())
            {
                var u = db.Users.Where(x => x.UserId == uid).Select(x => new { x.Username, x.FullName, x.Email, x.Phone }).FirstOrDefault();
                if (u == null) return;

                litUsername.Text = HttpUtility.HtmlEncode(u.Username);
                txtFullName.Text = u.FullName;
                txtEmail.Text = u.Email;
                txtPhone.Text = PhoneHelper.Normalize(u.Phone);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = Regex.Replace(txtFullName.Text.Trim(), @"\s+", " ");
            string email = txtEmail.Text.Trim();
            string phone = PhoneHelper.Normalize(txtPhone.Text);

            // Kiểm tra giống trang Đăng ký (luôn kiểm tra ở server)
            if (fullName.Length < 2 || fullName.Length > 100) { ShowMsg("danger", "Họ và tên phải từ 2 đến 100 ký tự."); return; }
            if (email.Length > 100 || !EmailRx.IsMatch(email)) { ShowMsg("danger", "Email không hợp lệ."); return; }
            if (!PhoneHelper.IsValid(phone)) { ShowMsg("danger", PhoneHelper.ErrorText); return; }   // bắt buộc
            txtPhone.Text = phone;   // hiển thị lại dạng đã chuẩn hóa

            int uid = ShopHelper.CurrentUserId(Session);
            using (var db = new PerfumeShopDBEntities())
            {
                var user = db.Users.FirstOrDefault(x => x.UserId == uid);
                if (user == null) { ShowMsg("danger", "Không tìm thấy tài khoản."); return; }

                if (db.Users.Any(x => x.Email == email && x.UserId != uid))
                {
                    ShowMsg("danger", "Email này đã được tài khoản khác sử dụng.");
                    return;
                }
                if (db.Users.Any(x => x.Phone == phone && x.UserId != uid))
                {
                    ShowMsg("danger", "Số điện thoại này đã được tài khoản khác sử dụng.");
                    return;
                }

                user.FullName = fullName;
                user.Email = email;
                user.Phone = phone;

                try
                {
                    db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    ShowMsg("danger", "Không thể lưu thay đổi. Email có thể đã tồn tại, vui lòng thử lại.");
                    return;
                }
            }

            Session["FullName"] = fullName; // để tên trên thanh menu cập nhật

            // Chuyển trang để tên mới hiện ngay trên menu và F5 không gửi lại form
            Response.Redirect("~/MyAccount.aspx?saved=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        // =====================================================================
        //  LỊCH SỬ MUA HÀNG
        // =====================================================================

        private void LoadOrders()
        {
            if (AuthHelper.IsAdmin(Session)) return;

            int uid = ShopHelper.CurrentUserId(Session);
            int page = Math.Max(1, ToInt(Request.QueryString["page"]));

            using (var db = new PerfumeShopDBEntities())
            {
                // Hiện mọi đơn của khách (không có chức năng xóa); lọc theo ngày đặt nếu có chọn
                var q = db.Orders.Where(o => o.UserId == uid);

                DateTime from, to;
                bool hasFrom = TryDate(Request.QueryString["from"], out from);
                bool hasTo = TryDate(Request.QueryString["to"], out to);
                if (hasFrom && hasTo && to.Date < from.Date)
                {
                    ShowMsg("warning", "Ngày bắt đầu phải trước hoặc bằng ngày kết thúc. Đang hiển thị tất cả đơn hàng.");
                    hasFrom = false;
                    hasTo = false;
                }
                if (hasFrom) q = q.Where(o => o.OrderDate >= from);
                if (hasTo)
                {
                    DateTime toEnd = to.Date.AddDays(1);   // đến hết ngày "Đến ngày"
                    q = q.Where(o => o.OrderDate < toEnd);
                }
                bool filtered = hasFrom || hasTo;

                int total = q.Count();
                int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
                if (page > totalPages) page = totalPages;

                var orders = q
                    .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.OrderId)
                    .Skip((page - 1) * PageSize).Take(PageSize)
                    .ToList();

                var ids = orders.Select(o => o.OrderId).ToList();
                var lines = db.OrderDetails
                    .Where(d => ids.Contains(d.OrderId))
                    .Select(d => new
                    {
                        d.OrderId,
                        d.Quantity,
                        d.UnitPrice,
                        d.ProductVariant.VolumeMl,
                        d.ProductVariant.ProductId,
                        Name = d.ProductVariant.Product.Name,
                        d.ProductVariant.Product.ImageUrl
                    })
                    .ToList();

                var rows = new List<OrderRow>();
                foreach (var o in orders)
                {
                    string st = (o.Status ?? "").Trim();

                    var sb = new StringBuilder();
                    foreach (var l in lines.Where(x => x.OrderId == o.OrderId))
                    {
                        sb.Append("<div class='co-line'>");
                        sb.Append("<a class='co-thumb' href='" + ResolveUrl("~/ProductDetail.aspx?id=" + l.ProductId) + "'>" + ShopHelper.ImageHtml(l.ImageUrl, l.Name) + "</a>");
                        sb.Append("<div class='co-line-info'><a class='co-line-name' href='" + ResolveUrl("~/ProductDetail.aspx?id=" + l.ProductId) + "'>" + HttpUtility.HtmlEncode(l.Name) + "</a>");
                        sb.Append("<div class='co-line-meta'>" + l.VolumeMl + "ml &times; " + l.Quantity + "</div></div>");
                        sb.Append("<div class='co-line-total'>" + ShopHelper.Money(l.UnitPrice * l.Quantity) + "</div></div>");
                    }

                    rows.Add(new OrderRow
                    {
                        OrderId = o.OrderId,
                        DateText = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                        Status = st,
                        BadgeClass = BadgeClass(st),
                        ItemsHtml = sb.ToString(),
                        Receiver = o.ReceiverName + " - " + o.Phone,
                        PaymentText = ShopHelper.PaymentText(o.PaymentMethod),
                        TotalText = ShopHelper.Money(o.TotalAmount),
                        NoteHtml = BuildNote(st, o.CancelReason),
                        CanRequestCancel = st == ST_PENDING,
                        CanConfirmReceived = st == ST_SHIPPING,
                        InvoiceHtml = BuildInvoiceLinks(o.OrderId, st)
                    });
                }

                rptOrders.DataSource = rows;
                rptOrders.DataBind();
                pnlNoOrders.Visible = total == 0;
                litNoOrders.Text = filtered ? "Không có đơn hàng nào trong khoảng ngày đã chọn." : "Bạn chưa có đơn hàng nào.";
                litPager.Text = BuildPager(page, totalPages, FilterQuery(hasFrom ? from : (DateTime?)null, hasTo ? to : (DateTime?)null));
            }
        }

        /// <summary>Phần "from=...&amp;to=..." của địa chỉ trang (rỗng nếu không lọc).</summary>
        private static string FilterQuery(DateTime? from, DateTime? to)
        {
            var parts = new List<string>();
            if (from.HasValue) parts.Add("from=" + from.Value.ToString(DateFmt));
            if (to.HasValue) parts.Add("to=" + to.Value.ToString(DateFmt));
            return string.Join("&", parts);
        }

        /// <summary>Liên kết tải hóa đơn PDF / Excel (đơn Chờ xác nhận, Đang giao, Đã giao thành công, Hoàn thành).</summary>
        private string BuildInvoiceLinks(int orderId, string status)
        {
            if (!InvoiceHelper.CanInvoice(status)) return "";

            string pdf = ResolveUrl("~/InvoiceDownload.ashx?id=" + orderId + "&format=pdf");
            string xlsx = ResolveUrl("~/InvoiceDownload.ashx?id=" + orderId + "&format=xlsx");
            return "<div class='oh-invoice'>Hóa đơn:"
                + "<a href='" + pdf + "'><i class='bi bi-file-earmark-pdf me-1'></i>PDF</a>"
                + "<a href='" + xlsx + "'><i class='bi bi-file-earmark-excel me-1'></i>Excel</a></div>";
        }

        private static string BadgeClass(string status)
        {
            switch (status)
            {
                case ST_PENDING: return "bg-warning text-dark";
                case ST_SHIPPING: return "bg-primary";
                case ST_DELIVERED: return "bg-dark";
                case ST_COMPLETED: return "bg-success";
                case ST_CANCEL_REQ: return "bg-info text-dark";
                case ST_CANCELLED: return "bg-secondary";
                default: return "bg-light text-dark";
            }
        }

        private static string BuildNote(string status, string reason)
        {
            string r = string.IsNullOrWhiteSpace(reason) ? "" : "<div>Lý do: " + HttpUtility.HtmlEncode(reason) + "</div>";

            switch (status)
            {
                case ST_PENDING:
                    return "<div class='oh-note'>Đơn đang chờ cửa hàng xác nhận. Bạn có thể gửi yêu cầu hủy trước khi đơn được xác nhận.</div>";
                case ST_SHIPPING:
                    return "<div class='oh-note'>Đơn đang được giao nên không thể hủy. Khi nhận được sản phẩm, hãy bấm \"Đã nhận hàng\".</div>";
                case ST_DELIVERED:
                    return "<div class='oh-note'>Bạn đã xác nhận nhận hàng. Cửa hàng đang xác nhận thanh toán.</div>";
                case ST_COMPLETED:
                    return "<div class='oh-note'>Đơn hàng đã hoàn thành. Cảm ơn bạn đã mua sắm!</div>";
                case ST_CANCEL_REQ:
                    return "<div class='oh-note oh-note-warn'>Yêu cầu hủy đã được gửi, đang chờ cửa hàng xử lý." + r + "</div>";
                case ST_CANCELLED:
                    return "<div class='oh-note oh-note-warn'>Đơn đã được hủy." + r + "</div>";
                default:
                    return "";
            }
        }

        private static string BuildPager(int page, int totalPages, string filterQuery)
        {
            if (totalPages <= 1) return "";

            var sb = new StringBuilder();
            sb.Append("<nav class='mt-3'><ul class='pagination justify-content-center flex-wrap'>");
            for (int i = 1; i <= totalPages; i++)
            {
                var qs = new List<string>();
                if (i > 1) qs.Add("page=" + i);
                if (filterQuery != "") qs.Add(filterQuery);
                sb.Append("<li class='page-item" + (i == page ? " active" : "") + "'><a class='page-link' href='MyAccount.aspx"
                    + (qs.Count > 0 ? "?" + string.Join("&", qs) : "") + "'>" + i + "</a></li>");
            }
            sb.Append("</ul></nav>");
            return sb.ToString();
        }

        // =====================================================================
        //  LỌC THEO NGÀY
        // =====================================================================

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MyAccount.aspx" + QueryWith(null), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MyAccount.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        /// <summary>Dựng "?flag&amp;from=...&amp;to=..." từ ô lọc ngày hiện tại (chỉ giữ ngày hợp lệ). Trả về rỗng nếu không có gì.</summary>
        private string QueryWith(string flag)
        {
            DateTime f, t;
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(flag)) parts.Add(flag);
            if (TryDate(txtFrom.Text, out f)) parts.Add("from=" + f.ToString(DateFmt));
            if (TryDate(txtTo.Text, out t)) parts.Add("to=" + t.ToString(DateFmt));
            return parts.Count == 0 ? "" : "?" + string.Join("&", parts);
        }

        // =====================================================================
        //  YÊU CẦU HỦY / XÁC NHẬN ĐÃ NHẬN HÀNG
        //  (việc kiểm tra trạng thái và chủ đơn nằm trong ShopHelper)
        // =====================================================================

        protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (AuthHelper.IsAdmin(Session)) return;
            int orderId = ToInt(Convert.ToString(e.CommandArgument));
            if (orderId == 0) return;

            int uid = ShopHelper.CurrentUserId(Session);
            string error;
            string flag;

            if (e.CommandName == "RequestCancel")
            {
                var ddl = e.Item.FindControl("ddlReason") as DropDownList;
                string reason = ddl == null ? "" : ddl.SelectedValue;
                if (reason.Length > 255) reason = reason.Substring(0, 255);
                error = ShopHelper.CustomerRequestCancel(uid, orderId, reason);
                flag = "cancel=1";
            }
            else if (e.CommandName == "ConfirmReceived")
            {
                error = ShopHelper.CustomerConfirmReceived(uid, orderId);
                flag = "received=1";
            }
            else
            {
                return;
            }

            if (error != null)
            {
                ShowMsg("warning", error);
                LoadOrders();   // hiện lại theo trạng thái mới nhất
                return;
            }

            RedirectBack(flag);
        }

        /// <summary>Quay lại trang cá nhân, giữ nguyên số trang và bộ lọc ngày đang xem (nếu trang đó hết đơn thì tự lùi về trang cuối).</summary>
        private void RedirectBack(string flag)
        {
            int page = ToInt(Request.QueryString["page"]);
            string url = "~/MyAccount.aspx" + QueryWith(flag);
            if (page > 1) url += (url.Contains("?") ? "&" : "?") + "page=" + page;
            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        // =====================================================================
        //  TIỆN ÍCH
        // =====================================================================

        private void ShowMsg(string type, string text)
        {
            litMsg.Text = "<div class='alert alert-" + type + "' role='alert'>" + HttpUtility.HtmlEncode(text) + "</div>";
        }

        private static int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) && n > 0 ? n : 0;
        }
    }
}
