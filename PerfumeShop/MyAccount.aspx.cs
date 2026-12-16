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
    /// Trang cá nhân: sửa tên / email / số điện thoại và xem lịch sử mua hàng.
    /// Đơn "Chờ xác nhận" có thể gửi yêu cầu hủy (chuyển sang "Yêu cầu hủy", admin sẽ hủy ở Admin/Orders.aspx).
    /// Đơn "Đã xác nhận" thì không hủy được.
    /// </summary>
    public partial class MyAccount : System.Web.UI.Page
    {
        // Phải trùng với chữ mà Admin/Orders.aspx.cs đang dùng
        private const string ST_PENDING = "Chờ xác nhận";
        private const string ST_CONFIRMED = "Đã xác nhận";
        private const string ST_CANCEL_REQ = "Yêu cầu hủy";
        private const string ST_CANCELLED = "Đã hủy";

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
            public bool CanDelete { get; set; }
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

            if (!IsPostBack)
            {
                LoadProfile();
                LoadOrders();

                if (Request.QueryString["saved"] == "1") ShowMsg("success", "Đã cập nhật thông tin cá nhân.");
                if (Request.QueryString["cancel"] == "1") ShowMsg("success", "Đã gửi yêu cầu hủy. Cửa hàng sẽ xử lý sớm nhất có thể.");
                if (Request.QueryString["deleted"] == "1") ShowMsg("success", "Đã xóa đơn hàng khỏi lịch sử của bạn.");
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
            int uid = ShopHelper.CurrentUserId(Session);
            int page = Math.Max(1, ToInt(Request.QueryString["page"]));

            using (var db = new PerfumeShopDBEntities())
            {
                // Đơn khách đã "xóa" (ẩn) thì không hiện trong lịch sử; Admin vẫn thấy bình thường
                var q = db.Orders.Where(o => o.UserId == uid && !o.IsHiddenByUser);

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
                        CanDelete = st == ST_CANCELLED,
                        InvoiceHtml = BuildInvoiceLinks(o.OrderId, st)
                    });
                }

                rptOrders.DataSource = rows;
                rptOrders.DataBind();
                pnlNoOrders.Visible = total == 0;
                litPager.Text = BuildPager(page, totalPages);
            }
        }

        /// <summary>Liên kết tải hóa đơn PDF / Excel (chỉ đơn Chờ xác nhận và Đã xác nhận).</summary>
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
                case ST_CONFIRMED: return "bg-success";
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
                case ST_CONFIRMED:
                    return "<div class='oh-note'>Đơn đã được xác nhận nên không thể hủy.</div>";
                case ST_CANCEL_REQ:
                    return "<div class='oh-note oh-note-warn'>Yêu cầu hủy đã được gửi, đang chờ cửa hàng xử lý." + r + "</div>";
                case ST_CANCELLED:
                    return "<div class='oh-note oh-note-warn'>Đơn đã được hủy." + r + "</div>";
                default:
                    return "";
            }
        }

        private static string BuildPager(int page, int totalPages)
        {
            if (totalPages <= 1) return "";

            var sb = new StringBuilder();
            sb.Append("<nav class='mt-3'><ul class='pagination justify-content-center flex-wrap'>");
            for (int i = 1; i <= totalPages; i++)
            {
                sb.Append("<li class='page-item" + (i == page ? " active" : "") + "'><a class='page-link' href='MyAccount.aspx"
                    + (i > 1 ? "?page=" + i : "") + "'>" + i + "</a></li>");
            }
            sb.Append("</ul></nav>");
            return sb.ToString();
        }

        // =====================================================================
        //  GỬI YÊU CẦU HỦY
        // =====================================================================

        protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int orderId = ToInt(Convert.ToString(e.CommandArgument));
            if (orderId == 0) return;

            if (e.CommandName == "RequestCancel")
            {
                var ddl = e.Item.FindControl("ddlReason") as DropDownList;
                string reason = ddl == null ? "" : ddl.SelectedValue;
                if (reason.Length > 255) reason = reason.Substring(0, 255);
                RequestCancel(orderId, reason);
            }
            else if (e.CommandName == "DeleteOrder")
            {
                DeleteOrder(orderId);
            }
        }

        private void RequestCancel(int orderId, string reason)
        {
            int uid = ShopHelper.CurrentUserId(Session);
            using (var db = new PerfumeShopDBEntities())
            {
                // Lọc theo UserId: khách không thể hủy đơn của người khác
                var o = db.Orders.FirstOrDefault(x => x.OrderId == orderId && x.UserId == uid);
                if (o == null) { ShowMsg("danger", "Không tìm thấy đơn hàng."); return; }

                if ((o.Status ?? "").Trim() != ST_PENDING)
                {
                    ShowMsg("warning", "Đơn hàng này đã được xử lý nên không thể gửi yêu cầu hủy.");
                    return;
                }

                o.Status = ST_CANCEL_REQ;
                o.CancelReason = reason;
                db.SaveChanges();
            }

            RedirectBack("cancel=1");
        }

        /// <summary>
        /// "Xóa" đơn khỏi lịch sử của khách = ẩn đơn (IsHiddenByUser = true), dữ liệu vẫn còn cho Admin.
        /// Chỉ ẩn được đơn của chính mình và đã ở trạng thái "Đã hủy".
        /// </summary>
        private void DeleteOrder(int orderId)
        {
            int uid = ShopHelper.CurrentUserId(Session);
            using (var db = new PerfumeShopDBEntities())
            {
                var o = db.Orders.FirstOrDefault(x => x.OrderId == orderId && x.UserId == uid);
                if (o == null) { ShowMsg("danger", "Không tìm thấy đơn hàng."); return; }

                if ((o.Status ?? "").Trim() != ST_CANCELLED)
                {
                    ShowMsg("warning", "Chỉ xóa được đơn hàng đã hủy.");
                    return;
                }

                o.IsHiddenByUser = true;
                db.SaveChanges();
            }

            RedirectBack("deleted=1");
        }

        /// <summary>Quay lại trang cá nhân, giữ nguyên số trang đang xem (nếu trang đó hết đơn thì tự lùi về trang cuối).</summary>
        private void RedirectBack(string flag)
        {
            int page = ToInt(Request.QueryString["page"]);
            Response.Redirect("~/MyAccount.aspx?" + flag + (page > 1 ? "&page=" + page : ""), false);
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
