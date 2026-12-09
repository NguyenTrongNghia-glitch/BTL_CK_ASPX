using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;

namespace PerfumeShop.Admin
{
    public partial class Default : System.Web.UI.Page
    {
        // Dữ liệu cho Chart.js (JSON)
        protected string ChartLabels = "[]";
        protected string ChartValues = "[]";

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
                decimal revenue = db.Orders.Sum(o => (decimal?)o.TotalAmount) ?? 0;
                litRevenue.Text = Vnd(revenue);
                litOrders.Text = db.Orders.Count().ToString("N0", Vi);
                litProducts.Text = db.Products.Count(p => p.IsActive == true).ToString("N0", Vi);
                litUsers.Text = db.Users.Count().ToString("N0", Vi);

                // ===== 2. Biểu đồ doanh thu 6 tháng gần nhất =====
                DateTime today = DateTime.Today;
                DateTime start = new DateTime(today.Year, today.Month, 1).AddMonths(-5);

                var raw = db.Orders
                    .Where(o => o.OrderDate >= start)
                    .Select(o => new { o.OrderDate, o.TotalAmount })
                    .ToList();

                var labels = new List<string>();
                var values = new List<decimal>();
                for (int i = 0; i < 6; i++)
                {
                    DateTime m = start.AddMonths(i);
                    labels.Add(m.ToString("MM/yyyy"));
                    values.Add(raw
                        .Where(r => ((DateTime)r.OrderDate).Year == m.Year && ((DateTime)r.OrderDate).Month == m.Month)
                        .Sum(r => (decimal)r.TotalAmount));
                }

                var js = new JavaScriptSerializer();
                ChartLabels = js.Serialize(labels);
                ChartValues = js.Serialize(values);

                // ===== 3. Top 5 sản phẩm bán chạy =====
                var best = db.OrderDetails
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
