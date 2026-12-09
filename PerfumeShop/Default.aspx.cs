using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

namespace PerfumeShop
{
    /// <summary>Trang chủ bán hàng - dùng chung cho khách và người dùng đã đăng nhập.</summary>
    public partial class Default : System.Web.UI.Page
    {
        private static readonly Regex EmailRx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        /// <summary>Mỗi trang của dải trượt hiện 4 sản phẩm; mỗi khu tối đa 3 trang (12 sản phẩm mới nhất).</summary>
        private const int ItemsPerPage = 4;
        private const int MaxPages = 3;

        /// <summary>Dữ liệu một thẻ sản phẩm (public để Repeater đọc được bằng Eval).</summary>
        public sealed class ProductCard
        {
            public int ProductId { get; set; }
            public string Name { get; set; }
            public string Brand { get; set; }
            public string Gender { get; set; }
            public string ImgHtml { get; set; }
            public string Volumes { get; set; }
            public string PriceText { get; set; }
            public string Url { get; set; }
        }

        /// <summary>Một trang (slide) của dải trượt, chứa tối đa 4 thẻ sản phẩm.</summary>
        public sealed class PageGroup
        {
            public bool IsFirst { get; set; }
            public List<ProductCard> Items { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGenderSection("Nam", "carNam", rptNam, pnlEmptyNam, litCountNam, litNavNam);
                LoadGenderSection("Nữ", "carNu", rptNu, pnlEmptyNu, litCountNu, litNavNu);
                LoadGenderSection("Unisex", "carUnisex", rptUnisex, pnlEmptyUnisex, litCountUnisex, litNavUnisex);
            }
        }

        /// <summary>Nạp sản phẩm mới nhất của một giới tính vào Repeater tương ứng + hiện tổng số sản phẩm.</summary>
        private void LoadGenderSection(string gender, string carouselId, Repeater rpt, Panel emptyPanel, Literal countLit, Literal navLit)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var q = db.Products.Where(p => p.IsActive && p.Gender == gender);

                int total = q.Count();

                var rows = q
                    .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.ProductId)
                    .Select(p => new
                    {
                        p.ProductId,
                        p.Name,
                        BrandName = p.Brand.BrandName,
                        p.Gender,
                        p.ImageUrl,
                        MinPrice = p.ProductVariants.Min(v => (decimal?)v.Price),
                        MaxPrice = p.ProductVariants.Max(v => (decimal?)v.Price)
                    })
                    .Take(ItemsPerPage * MaxPages)
                    .ToList();

                var ids = rows.Select(r => r.ProductId).ToList();
                var vols = db.ProductVariants
                    .Where(v => ids.Contains(v.ProductId))
                    .Select(v => new { v.ProductId, v.VolumeMl })
                    .ToList();

                var cards = rows.Select(r => new ProductCard
                {
                    ProductId = r.ProductId,
                    Name = r.Name,
                    Brand = r.BrandName,
                    Gender = r.Gender,
                    ImgHtml = ImgHtml(r.ImageUrl, r.Name),
                    Volumes = VolumesHtml(vols.Where(v => v.ProductId == r.ProductId).Select(v => v.VolumeMl)),
                    PriceText = PriceText(r.MinPrice, r.MaxPrice),
                    // Chưa có trang chi tiết sản phẩm -> tạm dẫn sang danh sách đã lọc theo tên.
                    // Khi có ProductDetail.aspx, đổi thành: ResolveUrl("~/ProductDetail.aspx?id=" + r.ProductId)
                    Url = ResolveUrl("~/Products.aspx?q=" + HttpUtility.UrlEncode(r.Name))
                }).ToList();

                // Chia thành từng trang 4 sản phẩm
                var pages = new List<PageGroup>();
                for (int i = 0; i < cards.Count; i += ItemsPerPage)
                {
                    pages.Add(new PageGroup
                    {
                        IsFirst = i == 0,
                        Items = cards.Skip(i).Take(ItemsPerPage).ToList()
                    });
                }

                rpt.DataSource = pages;
                rpt.DataBind();
                navLit.Text = BuildNav(carouselId, pages.Count);
                emptyPanel.Visible = cards.Count == 0;
                countLit.Text = total.ToString("N0", Vi) + " sản phẩm";
            }
        }

        /// <summary>Chấm tròn + mũi tên trước/sau. Chỉ có khi từ 2 trang trở lên.</summary>
        private static string BuildNav(string carouselId, int pageCount)
        {
            if (pageCount < 2) return "";

            var sb = new System.Text.StringBuilder();
            sb.Append("<div class='gs-dots'>");
            for (int i = 0; i < pageCount; i++)
            {
                sb.Append("<button type='button' data-bs-target='#" + carouselId + "' data-bs-slide-to='" + i + "'"
                    + (i == 0 ? " class='active' aria-current='true'" : "") + " aria-label='Trang " + (i + 1) + "'></button>");
            }
            sb.Append("</div>");

            sb.Append("<button class='gs-arrow gs-prev' type='button' data-bs-target='#" + carouselId + "' data-bs-slide='prev' aria-label='Trước'><i class='bi bi-chevron-left'></i></button>");
            sb.Append("<button class='gs-arrow gs-next' type='button' data-bs-target='#" + carouselId + "' data-bs-slide='next' aria-label='Sau'><i class='bi bi-chevron-right'></i></button>");
            return sb.ToString();
        }

        // =====================================================================
        //  TIỆN ÍCH CHO THẺ SẢN PHẨM (cùng cách làm với Products.aspx.cs)
        // =====================================================================

        private string ImgHtml(string url, string alt)
        {
            url = (url ?? "").Trim();

            bool absolute = url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                         || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

            if (url == "" || (!absolute && url.Contains(":")))
            {
                return "<div class='p-ph'><i class='bi bi-droplet-half'></i></div>";
            }

            string src = absolute ? url
                       : url.StartsWith("~/") ? ResolveUrl(url)
                       : url.StartsWith("/") ? url
                       : ResolveUrl("~/" + url);

            return "<img src='" + HttpUtility.HtmlAttributeEncode(src) + "' alt='" + HttpUtility.HtmlAttributeEncode(alt ?? "") + "' loading='lazy' />";
        }

        private static string PriceText(decimal? min, decimal? max)
        {
            if (min == null) return "Liên hệ";
            if (max == null || min == max) return Money(min.Value);
            return "Từ " + Money(min.Value);
        }

        private static string Money(decimal d)
        {
            return d.ToString("N0", Vi) + " ₫";
        }

        private static string VolumesHtml(IEnumerable<int> volumes)
        {
            var list = volumes.Distinct().OrderBy(v => v).ToList();
            if (list.Count == 0) return "";
            return " &middot; " + string.Join(" / ", list.Select(v => v + "ml"));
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
