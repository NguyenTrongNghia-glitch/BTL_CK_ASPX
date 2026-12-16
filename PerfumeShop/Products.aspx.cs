using PerfumeShop.Helpers;
using System;

using System.Collections.Generic;

using System.Globalization;

using System.Linq;

using System.Text;

using System.Web;



namespace PerfumeShop

{

    /// <summary>

    /// Danh sách sản phẩm có lọc. Mọi bộ lọc đều nằm trên địa chỉ (query string), ví dụ:

    /// Products.aspx?gender=Nam&amp;brand=3&amp;scent=2&amp;conc=1&amp;q=dior&amp;sort=asc&amp;page=2

    /// </summary>

    public partial class Products : System.Web.UI.Page

    {

        private const int PageSize = 12;

        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        private static readonly string[] Genders = { "Nam", "Nữ", "Unisex" };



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



        // Bộ lọc hiện tại

        private string _gender = "";

        private string _q = "";

        private string _sort = "new";

        private int _brand, _scent, _conc, _page = 1;



        protected void Page_Load(object sender, EventArgs e)

        {

            if (IsPostBack) return; // postback duy nhất là ô tìm kiếm của Master (nó tự chuyển trang)



            ReadFilters();

            LoadProducts();

        }



        private void ReadFilters()

        {

            string g = (Request.QueryString["gender"] ?? "").Trim();

            _gender = Genders.FirstOrDefault(x => string.Equals(x, g, StringComparison.OrdinalIgnoreCase)) ?? "";



            _q = (Request.QueryString["q"] ?? "").Trim();

            if (_q.Length > 100) _q = _q.Substring(0, 100);



            string s = (Request.QueryString["sort"] ?? "").Trim().ToLowerInvariant();

            _sort = (s == "asc" || s == "desc") ? s : "new";



            _brand = ToInt(Request.QueryString["brand"]);

            _scent = ToInt(Request.QueryString["scent"]);

            _conc = ToInt(Request.QueryString["conc"]);

            _page = Math.Max(1, ToInt(Request.QueryString["page"]));

        }



        private static int ToInt(string s)

        {

            int n;

            return int.TryParse(s, out n) && n > 0 ? n : 0;

        }



        // =====================================================================

        //  TRUY VẤN

        // =====================================================================



        private void LoadProducts()

        {

            // Copy ra biến cục bộ để Entity Framework dịch được sang SQL

            string gender = _gender, kw = _q, sort = _sort;

            int brand = _brand, scent = _scent, conc = _conc;



            using (var db = new PerfumeShopDBEntities())

            {

                var q = db.Products.Where(p => p.IsActive);



                if (gender != "") q = q.Where(p => p.Gender == gender);

                if (brand > 0) q = q.Where(p => p.BrandId == brand);

                if (scent > 0) q = q.Where(p => p.ScentGroupId == scent);

                if (conc > 0) q = q.Where(p => p.ConcentrationId == conc);

                if (kw != "") q = q.Where(p => p.Name.Contains(kw) || p.Brand.BrandName.Contains(kw));



                int total = q.Count();

                int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));

                if (_page > totalPages) _page = totalPages;



                var proj = q.Select(p => new

                {

                    p.ProductId,

                    p.Name,

                    BrandName = p.Brand.BrandName,

                    p.Gender,

                    p.ImageUrl,

                    p.CreatedAt,

                    MinPrice = p.ProductVariants.Min(v => (decimal?)v.Price),

                    MaxPrice = p.ProductVariants.Max(v => (decimal?)v.Price)

                });



                if (sort == "asc") proj = proj.OrderBy(x => x.MinPrice).ThenBy(x => x.ProductId);

                else if (sort == "desc") proj = proj.OrderByDescending(x => x.MinPrice).ThenByDescending(x => x.ProductId);

                else proj = proj.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.ProductId);



                var rows = proj.Skip((_page - 1) * PageSize).Take(PageSize).ToList();



                // Các dung tích của những sản phẩm trong trang hiện tại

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

                    Url = HttpUtility.HtmlAttributeEncode(ReturnHelper.DetailUrl(r.ProductId, ReturnHelper.Build(CurrentFilters())))

                }).ToList();



                rptProducts.DataSource = cards;

                rptProducts.DataBind();

                pnlEmpty.Visible = cards.Count == 0;



                litCount.Text = total.ToString("N0", Vi) + " sản phẩm";

                litTitle.Text = HttpUtility.HtmlEncode(BuildTitle(db));

                litSort.Text = BuildSort();

                litPager.Text = BuildPager(totalPages);

                litFilters.Text = BuildFilters(db);

            }

        }



        // =====================================================================

        //  HIỂN THỊ

        // =====================================================================



        private string BuildTitle(PerfumeShopDBEntities db)

        {

            if (_q != "") return "Kết quả cho \"" + _q + "\"";

            if (_brand > 0)

            {

                int brandId = _brand;

                string b = db.Brands.Where(x => x.BrandId == brandId).Select(x => x.BrandName).FirstOrDefault();

                if (b != null) return "Thương hiệu " + b;

            }

            if (_gender != "") return "Nước hoa " + _gender;

            return "Tất cả nước hoa";

        }



        private string BuildSort()

        {

            var sb = new StringBuilder();

            sb.Append("<span class='text-muted small me-2'>Sắp xếp:</span>");

            sb.Append(SortLink("new", "Mới nhất"));

            sb.Append(SortLink("asc", "Giá tăng dần"));

            sb.Append(SortLink("desc", "Giá giảm dần"));

            return sb.ToString();

        }



        private string SortLink(string key, string text)

        {

            return "<a class='sort-pill" + (_sort == key ? " active" : "") + "' href='"

                 + HttpUtility.HtmlAttributeEncode(Url(_gender, _brand, _scent, _conc, _q, key, 1)) + "'>" + text + "</a>";

        }



        private string BuildFilters(PerfumeShopDBEntities db)

        {

            var sb = new StringBuilder();



            bool any = _gender != "" || _brand > 0 || _scent > 0 || _conc > 0 || _q != "";

            if (any)

            {

                sb.Append("<a class='btn btn-sm btn-outline-danger mb-3' href='" + ResolveUrl("~/Products.aspx") + "'><i class='bi bi-x-circle me-1'></i>Xóa bộ lọc</a>");

            }



            // Giới tính

            var g = new List<Tuple<string, string, bool>>();

            foreach (string name in Genders)

            {

                g.Add(Tuple.Create(name, Url(_gender == name ? "" : name, _brand, _scent, _conc, _q, _sort, 1), _gender == name));

            }

            sb.Append(Group("Giới tính", g));



            // Nhóm hương

            var scents = db.ScentGroups.OrderBy(x => x.Name).Select(x => new { x.ScentGroupId, x.Name }).ToList();

            sb.Append(Group("Nhóm hương", scents.Select(x => Tuple.Create(

                x.Name, Url(_gender, _brand, _scent == x.ScentGroupId ? 0 : x.ScentGroupId, _conc, _q, _sort, 1), _scent == x.ScentGroupId)).ToList()));



            // Nồng độ

            var concs = db.Concentrations.OrderBy(x => x.Name).Select(x => new { x.ConcentrationId, x.Name }).ToList();

            sb.Append(Group("Nồng độ", concs.Select(x => Tuple.Create(

                x.Name, Url(_gender, _brand, _scent, _conc == x.ConcentrationId ? 0 : x.ConcentrationId, _q, _sort, 1), _conc == x.ConcentrationId)).ToList()));



            // Thương hiệu

            var brands = db.Brands.Where(x => x.IsActive).OrderBy(x => x.BrandName).Select(x => new { x.BrandId, x.BrandName }).ToList();

            sb.Append(Group("Thương hiệu", brands.Select(x => Tuple.Create(

                x.BrandName, Url(_gender, _brand == x.BrandId ? 0 : x.BrandId, _scent, _conc, _q, _sort, 1), _brand == x.BrandId)).ToList()));



            return sb.ToString();

        }



        private static string Group(string title, List<Tuple<string, string, bool>> items)

        {

            if (items.Count == 0) return "";



            var sb = new StringBuilder();

            sb.Append("<div class='filter-group'><div class='filter-title'>" + HttpUtility.HtmlEncode(title) + "</div><ul class='list-unstyled mb-0'>");

            foreach (var it in items)

            {

                sb.Append("<li><a class='filter-link" + (it.Item3 ? " active" : "") + "' href='" + HttpUtility.HtmlAttributeEncode(it.Item2) + "'>"

                        + (it.Item3 ? "<i class='bi bi-check2 me-1'></i>" : "") + HttpUtility.HtmlEncode(it.Item1) + "</a></li>");

            }

            sb.Append("</ul></div>");

            return sb.ToString();

        }



        private string BuildPager(int totalPages)

        {

            if (totalPages <= 1) return "";



            int from = Math.Max(1, _page - 2);

            int to = Math.Min(totalPages, _page + 2);



            var sb = new StringBuilder();

            sb.Append("<nav class='mt-4'><ul class='pagination justify-content-center flex-wrap'>");



            sb.Append(PageItem("&laquo;", _page - 1, _page <= 1, false));

            if (from > 1) sb.Append(PageItem("1", 1, false, false));

            if (from > 2) sb.Append("<li class='page-item disabled'><span class='page-link'>…</span></li>");



            for (int i = from; i <= to; i++)

            {

                sb.Append(PageItem(i.ToString(), i, false, i == _page));

            }



            if (to < totalPages - 1) sb.Append("<li class='page-item disabled'><span class='page-link'>…</span></li>");

            if (to < totalPages) sb.Append(PageItem(totalPages.ToString(), totalPages, false, false));

            sb.Append(PageItem("&raquo;", _page + 1, _page >= totalPages, false));



            sb.Append("</ul></nav>");

            return sb.ToString();

        }



        private string PageItem(string text, int page, bool disabled, bool active)

        {

            string cls = "page-item" + (disabled ? " disabled" : "") + (active ? " active" : "");

            string href = disabled ? "#" : Url(_gender, _brand, _scent, _conc, _q, _sort, page);

            return "<li class='" + cls + "'><a class='page-link' href='" + HttpUtility.HtmlAttributeEncode(href) + "'>" + text + "</a></li>";

        }



        /// <summary>Bộ lọc hiện tại, dùng để ghi vào link sản phẩm (ret) để trang chi tiết biết đường quay lại.</summary>

        private ReturnHelper.Filters CurrentFilters()

        {

            return new ReturnHelper.Filters

            {

                Gender = _gender,
                Brand = _brand,
                Scent = _scent,
                Conc = _conc,
                Q = _q,
                Sort = _sort,
                Page = _page

            };

        }



        /// <summary>Ghép địa chỉ Products.aspx với các bộ lọc (bộ lọc rỗng/0 thì bỏ qua).</summary>

        private string Url(string gender, int brand, int scent, int conc, string q, string sort, int page)

        {

            return ReturnHelper.ProductsUrl(new ReturnHelper.Filters

            {

                Gender = gender,
                Brand = brand,
                Scent = scent,
                Conc = conc,
                Q = q,
                Sort = sort,
                Page = page

            });

        }



        // =====================================================================

        //  TIỆN ÍCH CHO THẺ SẢN PHẨM

        // =====================================================================



        private string ImgHtml(string url, string alt)

        {

            url = (url ?? "").Trim();



            bool absolute = url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)

                         || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);



            // Rỗng hoặc có dạng lạ (ví dụ "javascript:...") -> dùng khung trống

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

    }



}

