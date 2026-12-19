using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using PerfumeShop.Helpers;

namespace PerfumeShop.Admin
{
    public partial class Default : System.Web.UI.Page
    {
        // Dữ liệu cho Chart.js (JSON)
        protected string ChartLabels = "[]";
        protected string ChartAllValues = "[]";    // tổng doanh thu (đã thanh toán + đơn chưa hoàn thành)
        protected string ChartPaidValues = "[]";   // doanh thu đã thanh toán (chỉ đơn Hoàn thành)

        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            using (var db = new PerfumeShopDBEntities())
            {
                // ===== 1. Thẻ thống kê =====
                // Cùng quy tắc với trang Doanh thu: lấy từ RevenueHelper
                var totals = RevenueHelper.GetTotals();
                litRevenue.Text = Vnd(totals.AllRevenue);       // tổng (gồm chưa thanh toán)
                litPaidRevenue.Text = Vnd(totals.PaidRevenue);  // chỉ đã thanh toán
                litOrders.Text = db.Orders.Count().ToString("N0", Vi);
                litProducts.Text = db.Products.Count(p => p.IsActive == true).ToString("N0", Vi);
                litUsers.Text = db.Users.Count().ToString("N0", Vi);

                // ===== 2. Biểu đồ doanh thu 6 tháng gần nhất =====
                DateTime today = DateTime.Today;
                DateTime start = new DateTime(today.Year, today.Month, 1).AddMonths(-5);

                // Dùng chung RevenueHelper.Build (theo tháng) nên khớp từng con số với trang Doanh thu
                var rep = RevenueHelper.Build(start, today, true);

                var js = new JavaScriptSerializer();
                ChartLabels = js.Serialize(rep.Rows.Select(r => r.Label).ToList());
                ChartAllValues = js.Serialize(rep.Rows.Select(r => r.AllRevenue).ToList());
                ChartPaidValues = js.Serialize(rep.Rows.Select(r => r.Revenue).ToList());

                // ===== 3. Top 5 sản phẩm bán chạy =====
                // Chỉ tính đơn "Hoàn thành"
                var best = db.OrderDetails
                    .Where(d => d.Order.Status == RevenueHelper.ST_COMPLETED)
                    .GroupBy(d => d.ProductVariant.ProductId)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        Sold = g.Sum(x => (int?)x.Quantity) ?? 0,
                        Revenue = g.Sum(x => (decimal?)(x.Quantity * x.UnitPrice)) ?? 0
                    })
                    .OrderByDescending(x => x.Sold)
                    .Take(5)
                    .ToList();

                var ids = best.Select(b => b.ProductId).ToList();
                var info = db.Products
                    .Where(p => ids.Contains(p.ProductId))
                    .Select(p => new { p.ProductId, p.Name, Brand = p.Brand.BrandName })
                    .ToList();

                var bestRows = best.Select(b =>
                {
                    var n = info.First(x => x.ProductId == b.ProductId);
                    return new { n.Name, n.Brand, b.Sold, b.Revenue };
                }).ToList();

                rptBest.DataSource = bestRows;
                rptBest.DataBind();
                lblNoBest.Visible = bestRows.Count == 0;

                // ===== 4. Tồn kho thấp (<= 10) =====
                var low = db.ProductVariants
                    .Where(v => v.Stock <= 10)
                    .OrderBy(v => v.Stock)
                    .Take(8)
                    .Select(v => new { v.Product.Name, v.VolumeMl, v.Stock })
                    .ToList();

                rptLow.DataSource = low;
                rptLow.DataBind();
                lblNoLow.Visible = low.Count == 0;
            }
        }

        /// <summary>Định dạng tiền Việt: 1.250.000 ₫</summary>
        protected string Vnd(object value)
        {
            decimal d = Convert.ToDecimal(value ?? 0);
            return d.ToString("N0", Vi) + " ₫";
        }
    }
}
