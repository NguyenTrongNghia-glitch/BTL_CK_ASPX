using System;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using PerfumeShop.Helpers;

namespace PerfumeShop.Admin
{
    public partial class Orders : System.Web.UI.Page
    {
        // ===== Các giá trị trạng thái lưu trong cột Order.Status =====
        // Nếu CSDL của bạn đang dùng chữ khác thì sửa tại đây.
        private const string ST_PENDING = "Chờ xác nhận";
        private const string ST_CONFIRMED = "Đã xác nhận";
        private const string ST_CANCEL_REQ = "Yêu cầu hủy";   // khách bấm "Yêu cầu hủy" + chọn lý do
        private const string ST_CANCELLED = "Đã hủy";

        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private const string DateFmt = "yyyy-MM-dd";

        private static bool TryDate(string s, out DateTime d)
        {
            return DateTime.TryParseExact((s ?? "").Trim(), DateFmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out d);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            litMsg.Text = "";   // xóa thông báo cũ mỗi lần postback

            if (!IsPostBack)
            {
                ddlStatus.Items.Add(new ListItem("Tất cả trạng thái", ""));
                ddlStatus.Items.Add(new ListItem(ST_PENDING, ST_PENDING));
                ddlStatus.Items.Add(new ListItem(ST_CANCEL_REQ, ST_CANCEL_REQ));
                ddlStatus.Items.Add(new ListItem(ST_CONFIRMED, ST_CONFIRMED));
                ddlStatus.Items.Add(new ListItem(ST_CANCELLED, ST_CANCELLED));

                BindOrders();
            }
        }

        // =====================================================================
        //  DANH SÁCH
        // =====================================================================

        private void BindOrders()
        {
            string kw = txtSearch.Text.Trim();
            string status = ddlStatus.SelectedValue;

            // Lọc theo ngày đặt hàng (để trống ô nào thì không giới hạn phía đó)
            DateTime from, to;
            bool hasFrom = TryDate(txtFrom.Text, out from);
            bool hasTo = TryDate(txtTo.Text, out to);
            if (hasFrom && hasTo && to.Date < from.Date)
            {
                Msg(false, "Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
                return;
            }
            DateTime toEnd = hasTo ? to.Date.AddDays(1) : DateTime.MaxValue;   // đến hết ngày "Đến ngày"

            using (var db = new PerfumeShopDBEntities())
            {
                litPending.Text = db.Orders.Count(o => o.Status == ST_PENDING).ToString("N0", Vi);
                litCancelReq.Text = db.Orders.Count(o => o.Status == ST_CANCEL_REQ).ToString("N0", Vi);

                var q = db.Orders.AsQueryable();

                if (status != "") q = q.Where(o => o.Status == status);
                if (hasFrom) q = q.Where(o => o.OrderDate >= from);
                if (hasTo) q = q.Where(o => o.OrderDate < toEnd);

                if (kw != "")
                {
                    // Từ khóa dạng số điện thoại (có dấu cách, +84...) được chuẩn hóa trước khi tìm
                    string kwPhone = PhoneHelper.SearchKey(kw);

                    int kwId;
                    if (int.TryParse(kw.TrimStart('#'), out kwId))
                        q = q.Where(o => o.OrderId == kwId || o.ReceiverName.Contains(kw) || o.Phone.Contains(kw) || o.Phone.Contains(kwPhone));
                    else
                        q = q.Where(o => o.ReceiverName.Contains(kw) || o.Phone.Contains(kw) || o.Phone.Contains(kwPhone));
                }

                var data = q
                    .OrderByDescending(o => o.Status == ST_CANCEL_REQ)   // yêu cầu hủy lên đầu
                    .ThenByDescending(o => o.OrderId)
                    .Select(o => new
                    {
                        o.OrderId,
                        o.OrderDate,
                        o.ReceiverName,
                        o.Phone,
                        o.TotalAmount,
                        o.PaymentMethod,
                        o.Status,
                        o.CancelReason
                    })
                    .ToList();

                gvOrders.DataSource = data;
                gvOrders.DataBind();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            gvOrders.PageIndex = 0;
            BindOrders();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlStatus.SelectedIndex = 0;
            txtFrom.Text = "";
            txtTo.Text = "";
            gvOrders.PageIndex = 0;
            BindOrders();
        }

        protected void gvOrders_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvOrders.PageIndex = e.NewPageIndex;
            BindOrders();
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            switch (e.CommandName)
            {
                case "ViewOrder":
                    ShowDetail(id);
                    break;
                case "ConfirmOrder":
                    ConfirmOrder(id);
                    BindOrders();
                    break;
                case "CancelOrder":
                    CancelOrder(id);
                    BindOrders();
                    break;
            }
        }

        // =====================================================================
        //  XÁC NHẬN / HỦY
        // =====================================================================

        private void ConfirmOrder(int id)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var o = db.Orders.Find(id);
                if (o == null) { Msg(false, "Không tìm thấy đơn hàng."); return; }

                if (Norm(o.Status) != ST_PENDING)
                {
                    Msg(false, "Chỉ xác nhận được đơn đang ở trạng thái \"" + ST_PENDING + "\".");
                    return;
                }

                o.Status = ST_CONFIRMED;
                db.SaveChanges();
                Msg(true, "Đã xác nhận đơn hàng #" + id + ".");
            }
        }

        private void CancelOrder(int id)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var o = db.Orders.Find(id);
                if (o == null) { Msg(false, "Không tìm thấy đơn hàng."); return; }

                if (Norm(o.Status) != ST_CANCEL_REQ)
                {
                    Msg(false, "Chỉ hủy được đơn mà khách hàng đã gửi yêu cầu hủy.");
                    return;
                }

                o.Status = ST_CANCELLED;   // giữ nguyên CancelReason của khách
                db.SaveChanges();
                Msg(true, "Đã hủy đơn hàng #" + id + ".");
            }
        }

        // =====================================================================
        //  CHI TIẾT
        // =====================================================================

        private void ShowDetail(int id)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var o = db.Orders.Find(id);
                if (o == null)
                {
                    Msg(false, "Không tìm thấy đơn hàng.");
                    ShowList();
                    return;
                }

                string st = Norm(o.Status);
                string reason = (o.CancelReason ?? "").Trim();

                hfOrderId.Value = id.ToString();
                pnlList.Visible = false;
                pnlDetail.Visible = true;

                litDetailTitle.Text = "Đơn hàng #" + id;
                litStatusBadge.Text = "<span class='badge " + StatusClass(st) + "'>" + Server.HtmlEncode(st) + "</span>";
                litOrderDate.Text = Dt(o.OrderDate);
                litReceiver.Text = Server.HtmlEncode(o.ReceiverName ?? "");
                litPhone.Text = Server.HtmlEncode(o.Phone ?? "");
                litAddress.Text = Server.HtmlEncode(o.Address ?? "");
                litPayment.Text = Server.HtmlEncode(o.PaymentMethod ?? "");
                litNote.Text = string.IsNullOrWhiteSpace(o.Note) ? "<span class='text-muted'>—</span>" : Server.HtmlEncode(o.Note);
                litTotal.Text = Vnd(o.TotalAmount);

                var items = db.OrderDetails
                    .Where(d => d.OrderId == id)
                    .Select(d => new
                    {
                        Name = d.ProductVariant.Product.Name,
                        d.ProductVariant.VolumeMl,
                        d.Quantity,
                        d.UnitPrice,
                        LineTotal = d.Quantity * d.UnitPrice
                    })
                    .ToList();

                rptItems.DataSource = items;
                rptItems.DataBind();

                // Lý do hủy của khách
                if (st == ST_CANCEL_REQ || st == ST_CANCELLED)
                {
                    pnlCancelInfo.Visible = true;
                    litCancelTitle.Text = st == ST_CANCEL_REQ ? "Khách hàng yêu cầu hủy đơn" : "Đơn đã được hủy";
                    litCancelReason.Text = reason == ""
                        ? "<span class='text-muted'>(Khách không ghi lý do)</span>"
                        : "Lý do: " + Server.HtmlEncode(reason);
                }
                else
                {
                    pnlCancelInfo.Visible = false;
                }

                btnConfirmDetail.Visible = (st == ST_PENDING);
                btnCancelDetail.Visible = (st == ST_CANCEL_REQ);
            }
        }

        private void ShowList()
        {
            pnlDetail.Visible = false;
            pnlList.Visible = true;
            BindOrders();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            ShowList();
        }

        protected void btnConfirmDetail_Click(object sender, EventArgs e)
        {
            int id = ToInt(hfOrderId.Value);
            ConfirmOrder(id);
            ShowDetail(id);
        }

        protected void btnCancelDetail_Click(object sender, EventArgs e)
        {
            int id = ToInt(hfOrderId.Value);
            CancelOrder(id);
            ShowDetail(id);
        }

        // =====================================================================
        //  TIỆN ÍCH
        // =====================================================================

        private void Msg(bool ok, string text)
        {
            litMsg.Text = "<div class='alert alert-" + (ok ? "success" : "danger") + " alert-dismissible fade show' role='alert'>"
                        + Server.HtmlEncode(text)
                        + "<button type='button' class='btn-close' data-bs-dismiss='alert'></button></div>";
        }

        private static int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }

        private static string Norm(object s)
        {
            return (Convert.ToString(s) ?? "").Trim();
        }

        protected bool IsPending(object status)
        {
            return Norm(status) == ST_PENDING;
        }

        protected bool IsCancelReq(object status)
        {
            return Norm(status) == ST_CANCEL_REQ;
        }

        protected string StatusClass(object status)
        {
            switch (Norm(status))
            {
                case ST_PENDING: return "bg-warning text-dark";
                case ST_CONFIRMED: return "bg-success";
                case ST_CANCEL_REQ: return "bg-danger";
                case ST_CANCELLED: return "bg-secondary";
                default: return "bg-light text-dark";
            }
        }

        /// <summary>Hiện lý do hủy ngay dưới nhãn trạng thái trong bảng danh sách.</summary>
        protected string ReasonHtml(object status, object reason)
        {
            string st = Norm(status);
            string r = Norm(reason);
            if ((st != ST_CANCEL_REQ && st != ST_CANCELLED) || r == "") return "";
            return "<div class='small text-danger mt-1'>Lý do: " + Server.HtmlEncode(r) + "</div>";
        }

        protected string Vnd(object value)
        {
            decimal d = Convert.ToDecimal(value ?? 0);
            return d.ToString("N0", Vi) + " ₫";
        }

        protected string Dt(object value)
        {
            if (value == null || value == DBNull.Value) return "—";
            return Convert.ToDateTime(value).ToString("dd/MM/yyyy HH:mm");
        }
    }
}
