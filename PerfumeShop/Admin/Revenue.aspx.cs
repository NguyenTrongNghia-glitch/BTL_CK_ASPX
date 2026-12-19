using System;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using PerfumeShop.Helpers;

namespace PerfumeShop.Admin
{
    /// <summary>
    /// Admin/Revenue.aspx: báo cáo doanh thu theo ngày hoặc theo tháng trong một khoảng thời gian,
    /// có biểu đồ, bảng chi tiết và nút xuất PDF / Excel (Admin/RevenueExport.ashx).
    /// Hiển thị 2 loại: Tổng doanh thu (đã thanh toán + đơn chưa hoàn thành) và Doanh thu đã thanh toán (chỉ đơn Hoàn thành, theo ngày xác nhận thanh toán).
    /// Số liệu lấy từ RevenueHelper, giống hệt Dashboard.
    /// </summary>
    public partial class Revenue : System.Web.UI.Page
    {
        // Dữ liệu cho Chart.js (JSON)
        protected string ChartLabels = "[]";
        protected string ChartValues = "[]";      // đã thanh toán
        protected string ChartAllValues = "[]";   // tổng (gồm chưa thanh toán)

        private const string DateFmt = "yyyy-MM-dd";
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        private const int PageSize = 10;   // số dòng mỗi trang của bảng chi tiết

        private int CurrentPage
        {
            get { return ViewState["pg"] == null ? 0 : (int)ViewState["pg"]; }
            set { ViewState["pg"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Mặc định: từ đầu tháng này đến hôm nay, xem theo ngày
                DateTime today = DateTime.Today;
                txtFrom.Text = new DateTime(today.Year, today.Month, 1).ToString(DateFmt);
                txtTo.Text = today.ToString(DateFmt);
                Render();
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            CurrentPage = 0;   // đổi bộ lọc thì về trang 1
            Render();
        }

        protected void btnPrev_Click(object sender, EventArgs e)
        {
            CurrentPage--;
            Render();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            CurrentPage++;
            Render();
        }

        private void Render()
        {
            DateTime from, to;
            if (!TryDate(txtFrom.Text, out from) || !TryDate(txtTo.Text, out to))
            {
                Fail("Vui lòng chọn ngày bắt đầu và ngày kết thúc hợp lệ.");
                return;
            }

            bool byMonth = ddlGroup.SelectedValue == "month";
            string error = RevenueHelper.Validate(from, to, byMonth);
            if (error != null)
            {
                Fail(error);
                return;
            }

            var rep = RevenueHelper.Build(from, to, byMonth);

            pnlResult.Visible = true;
            litMsg.Text = "";

            litRevenue.Text = Vnd(rep.TotalRevenue);        // đã thanh toán
            litAllRevenue.Text = Vnd(rep.AllRevenue);       // tổng
            litOrders.Text = rep.TotalOrders.ToString("N0", Vi);
            litItems.Text = rep.TotalItems.ToString("N0", Vi);
            litAvg.Text = Vnd(rep.AvgOrder);

            // Giải thích chênh lệch giữa 2 loại doanh thu và các đơn không tính (chỉ để Admin biết)
            string other = "";
            if (rep.PendingOrders > 0)
                other += " Chưa thanh toán: <strong>" + rep.PendingOrders.ToString("N0", Vi) + "</strong> đơn chưa hoàn thành (" + Vnd(rep.PendingAmount) + ").";
            string skipped = "";
            if (rep.CancelRequestOrders > 0)
                skipped += rep.CancelRequestOrders.ToString("N0", Vi) + " đơn yêu cầu hủy";
            if (rep.CancelledOrders > 0)
                skipped += (skipped.Length > 0 ? ", " : "") + rep.CancelledOrders.ToString("N0", Vi) + " đơn đã hủy";
            if (skipped.Length > 0)
                other += " Không tính: <strong>" + skipped + "</strong>.";
            litOther.Text = other;

            // Biểu đồ: đủ mọi ngày/tháng trong khoảng (kỳ không có đơn là cột 0)
            var js = new JavaScriptSerializer();
            ChartLabels = js.Serialize(rep.Rows.Select(r => byMonth ? r.Start.ToString("MM/yyyy") : r.Start.ToString("dd/MM")).ToList());
            ChartValues = js.Serialize(rep.Rows.Select(r => r.Revenue).ToList());
            ChartAllValues = js.Serialize(rep.Rows.Select(r => r.AllRevenue).ToList());
            litChartTitle.Text = "Doanh thu " + (byMonth ? "theo tháng" : "theo ngày") + " (" + rep.PeriodText + ")";

            // Bảng: chỉ các kỳ có đơn
            var rows = rep.RowsWithOrders;
            litColName.Text = byMonth ? "Tháng" : "Ngày";

            int pageCount = Math.Max(1, (int)Math.Ceiling(rows.Count / (double)PageSize));
            if (CurrentPage >= pageCount) CurrentPage = pageCount - 1;
            if (CurrentPage < 0) CurrentPage = 0;

            rptRows.DataSource = rows.Skip(CurrentPage * PageSize).Take(PageSize).ToList();
            rptRows.DataBind();
            lblEmpty.Visible = rows.Count == 0;

            pnlPager.Visible = pageCount > 1;
            litPageInfo.Text = "Trang " + (CurrentPage + 1) + " / " + pageCount + " (" + rows.Count + " dòng)";
            btnPrev.Enabled = CurrentPage > 0;
            btnNext.Enabled = CurrentPage < pageCount - 1;
            btnPrev.CssClass = "btn btn-sm btn-outline-secondary" + (btnPrev.Enabled ? "" : " disabled");
            btnNext.CssClass = "btn btn-sm btn-outline-secondary" + (btnNext.Enabled ? "" : " disabled");
            litFootOrders.Text = rep.TotalOrders.ToString("N0", Vi);
            litFootItems.Text = rep.TotalItems.ToString("N0", Vi);
            litFootRevenue.Text = Vnd(rep.TotalRevenue);
            litFootAllRevenue.Text = Vnd(rep.AllRevenue);

            // Nút xuất file: dùng đúng bộ lọc đang hiển thị
            string qs = "from=" + from.ToString(DateFmt) + "&to=" + to.ToString(DateFmt) + "&group=" + (byMonth ? "month" : "day");
            string pdf = ResolveUrl("~/Admin/RevenueExport.ashx?" + qs + "&format=pdf");
            string xlsx = ResolveUrl("~/Admin/RevenueExport.ashx?" + qs + "&format=xlsx");
            litExport.Text =
                "<a class='btn btn-sm btn-outline-danger' href='" + pdf + "'><i class='bi bi-file-earmark-pdf me-1'></i>Xuất PDF</a>" +
                "<a class='btn btn-sm btn-outline-success' href='" + xlsx + "'><i class='bi bi-file-earmark-excel me-1'></i>Xuất Excel</a>";
        }

        private void Fail(string message)
        {
            pnlResult.Visible = false;
            litMsg.Text = "<div class='alert alert-warning'>" + HttpUtility.HtmlEncode(message) + "</div>";
        }

        private static bool TryDate(string s, out DateTime d)
        {
            return DateTime.TryParseExact((s ?? "").Trim(), DateFmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out d);
        }

        /// <summary>Định dạng tiền Việt: 1.250.000 ₫</summary>
        protected string Vnd(object value)
        {
            decimal d = Convert.ToDecimal(value ?? 0);
            return d.ToString("N0", Vi) + " ₫";
        }
    }
}
