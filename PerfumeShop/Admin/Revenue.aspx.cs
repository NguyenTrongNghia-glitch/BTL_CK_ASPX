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
    /// Doanh thu chỉ tính các đơn "Đã xác nhận".
    /// </summary>
    public partial class Revenue : System.Web.UI.Page
    {
        // Dữ liệu cho Chart.js (JSON)
        protected string ChartLabels = "[]";
        protected string ChartValues = "[]";

        private const string DateFmt = "yyyy-MM-dd";
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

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

            litRevenue.Text = Vnd(rep.TotalRevenue);
            litOrders.Text = rep.TotalOrders.ToString("N0", Vi);
            litItems.Text = rep.TotalItems.ToString("N0", Vi);
            litAvg.Text = Vnd(rep.AvgOrder);

            // Các đơn chưa được tính vào doanh thu (chỉ để Admin biết)
            string other = "";
            if (rep.PendingOrders > 0)
                other += " Chưa tính: <strong>" + rep.PendingOrders.ToString("N0", Vi) + "</strong> đơn chờ xác nhận (" + Vnd(rep.PendingAmount) + ").";
            if (rep.CancelledOrders > 0)
                other += " <strong>" + rep.CancelledOrders.ToString("N0", Vi) + "</strong> đơn đã hủy.";
            litOther.Text = other;

            // Biểu đồ: đủ mọi ngày/tháng trong khoảng (kỳ không có đơn là cột 0)
            var js = new JavaScriptSerializer();
            ChartLabels = js.Serialize(rep.Rows.Select(r => byMonth ? r.Start.ToString("MM/yyyy") : r.Start.ToString("dd/MM")).ToList());
            ChartValues = js.Serialize(rep.Rows.Select(r => r.Revenue).ToList());
            litChartTitle.Text = "Doanh thu " + (byMonth ? "theo tháng" : "theo ngày") + " (" + rep.PeriodText + ")";

            // Bảng: chỉ các kỳ có đơn
            var rows = rep.RowsWithOrders;
            litColName.Text = byMonth ? "Tháng" : "Ngày";
            rptRows.DataSource = rows;
            rptRows.DataBind();
            lblEmpty.Visible = rows.Count == 0;
            litFootOrders.Text = rep.TotalOrders.ToString("N0", Vi);
            litFootItems.Text = rep.TotalItems.ToString("N0", Vi);
            litFootRevenue.Text = Vnd(rep.TotalRevenue);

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
