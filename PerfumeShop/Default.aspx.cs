using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace PerfumeShop
{
    /// <summary>Trang chủ bán hàng - dùng chung cho khách và người dùng đã đăng nhập.</summary>
    public partial class Default : System.Web.UI.Page
    {
        private static readonly Regex EmailRx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategoryCounts();
            }
        }

        /// <summary>Đếm số sản phẩm đang bán theo giới tính để hiện trên 3 ô danh mục.</summary>
        private void LoadCategoryCounts()
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var counts = db.Products
                    .Where(p => p.IsActive)
                    .GroupBy(p => p.Gender)
                    .Select(g => new { Gender = g.Key, N = g.Count() })
                    .ToList();

                litCountNam.Text = CountText(counts.Where(c => Same(c.Gender, "Nam")).Sum(c => c.N));
                litCountNu.Text = CountText(counts.Where(c => Same(c.Gender, "Nữ")).Sum(c => c.N));
                litCountUnisex.Text = CountText(counts.Where(c => Same(c.Gender, "Unisex")).Sum(c => c.N));
            }
        }

        private static bool Same(string a, string b)
        {
            return string.Equals((a ?? "").Trim(), b, StringComparison.OrdinalIgnoreCase);
        }

        private static string CountText(int n)
        {
            return n.ToString("N0", new CultureInfo("vi-VN")) + " sản phẩm";
        }

        /// <summary>
        /// Chỉ kiểm tra email và báo cảm ơn. Dự án chưa có bảng lưu email đăng ký;
        /// nếu cần lưu, hãy thêm bảng Subscribers và ghi vào đây.
        /// </summary>
        protected void btnSubscribe_Click(object sender, EventArgs e)
        {
            string email = txtNewsEmail.Text.Trim();

            if (email.Length > 100 || !EmailRx.IsMatch(email))
            {
                litNewsMsg.Text = "<div class='news-msg news-bad'>Email không hợp lệ, vui lòng kiểm tra lại.</div>";
                return;
            }

            txtNewsEmail.Text = "";
            litNewsMsg.Text = "<div class='news-msg news-ok'>Cảm ơn bạn! Chúng tôi sẽ gửi ưu đãi đến " + HttpUtility.HtmlEncode(email) + ".</div>";
        }
    }
}
