using System;

using System.Linq;

using System.Text;

using System.Web;

using PerfumeShop.Helpers;



namespace PerfumeShop

{

    /// <summary>

    /// Trang chi tiết sản phẩm: ProductDetail.aspx?id=...

    /// Có 2 nút: Thêm vào giỏ hàng (ở lại trang) và Mua ngay (thêm vào giỏ rồi sang trang thanh toán).

    /// Giỏ hàng lưu trong bảng CartItems theo tài khoản nên khách phải đăng nhập mới mua được.

    /// </summary>

    public partial class ProductDetail : System.Web.UI.Page

    {

        private int _productId;

        private ReturnHelper.Filters _ret;   // bộ lọc của danh sách mà khách đã xem trước đó

        private string _retQuery;            // bộ lọc đã chuẩn hóa, truyền tiếp sang thanh toán



        protected void Page_Load(object sender, EventArgs e)

        {

            _productId = ToInt(Request.QueryString["id"]);

            _ret = ReturnHelper.Parse(Request.QueryString[ReturnHelper.Key]);

            _retQuery = ReturnHelper.Build(_ret);



            // Nạp lại ở mọi request (kể cả postback) để dung tích đang chọn và giá luôn khớp với CSDL

            LoadProduct();

            // Admin chỉ xem: ẩn ô số lượng + nút mua, hiện dòng thông báo
            bool isAdmin = AuthHelper.IsAdmin(Session);
            pnlBuy.Visible = !isAdmin;
            pnlAdminNote.Visible = isAdmin && pnlDetail.Visible;



            if (!IsPostBack && Request.QueryString["added"] == "1" && pnlDetail.Visible)

            {

                ShowMsg("success", "Đã thêm sản phẩm vào giỏ hàng. <a class='alert-link' href='"

                    + ResolveUrl("~/Checkout.aspx") + RetSuffix("?") + "'>Xem giỏ hàng &amp; thanh toán</a>");

            }

        }



        // =====================================================================

        //  HIỂN THỊ SẢN PHẨM

        // =====================================================================



        private void LoadProduct()

        {

            using (var db = new PerfumeShopDBEntities())

            {

                var p = db.Products

                    .Where(x => x.ProductId == _productId && x.IsActive)

                    .Select(x => new

                    {

                        x.ProductId,

                        x.Name,

                        x.Description,

                        x.ImageUrl,

                        x.Gender,

                        x.BrandId,

                        BrandName = x.Brand.BrandName,

                        ConcName = x.Concentration.Name,

                        ScentName = x.ScentGroup.Name

                    })

                    .FirstOrDefault();



                if (p == null)

                {

                    pnlDetail.Visible = false;

                    pnlNotFound.Visible = true;

                    litCrumb.Text = "Không tìm thấy";

                    litFilterCrumbs.Text = "";

                    Title = "Không tìm thấy sản phẩm - PerfumeShop";

                    return;

                }



                var variants = db.ProductVariants

                    .Where(v => v.ProductId == _productId)

                    .OrderBy(v => v.VolumeMl)

                    .ToList();



                // Dung tích đang chọn: lấy từ form (khi postback), mặc định là dung tích đầu tiên còn hàng

                int selectedId = ToInt(Request.Form["variant"]);

                var current = variants.FirstOrDefault(v => v.VariantId == selectedId)

                           ?? variants.FirstOrDefault(v => v.Stock > 0)

                           ?? variants.FirstOrDefault();



                Title = p.Name + " - PerfumeShop";

                litCrumb.Text = HttpUtility.HtmlEncode(p.Name);

                litFilterCrumbs.Text = BuildFilterCrumbs(db, _ret);

                litImage.Text = ShopHelper.ImageHtml(p.ImageUrl, p.Name);

                litBrand.Text = HttpUtility.HtmlEncode(p.BrandName);

                litName.Text = HttpUtility.HtmlEncode(p.Name);

                litPrice.Text = current == null ? "Liên hệ" : ShopHelper.Money(current.Price);

                litStock.Text = BuildStock(current);

                litVariants.Text = BuildVariants(variants, current);



                litInfo.Text = BuildInfo(p.BrandId, p.BrandName, p.ConcName, p.ScentName, p.Gender);



                string desc = (p.Description ?? "").Trim();

                litDesc.Text = desc == "" ? "" :

                    "<section class='pd-desc'><h2>Mô tả sản phẩm</h2><p>"

                    + HttpUtility.HtmlEncode(desc).Replace("\r\n", "<br />").Replace("\n", "<br />")

                    + "</p></section>";

            }

        }



        /// <summary>

        /// Các cấp bộ lọc của danh sách (Giới tính, Nhóm hương, Thương hiệu, Nồng độ, Từ khóa).

        /// Mỗi cấp là một liên kết về danh sách gồm tất cả bộ lọc tới cấp đó.

        /// </summary>

        private static string BuildFilterCrumbs(PerfumeShopDBEntities db, ReturnHelper.Filters f)

        {

            var sb = new StringBuilder();

            var cum = new ReturnHelper.Filters();   // tích lũy dần theo từng cấp



            if (!string.IsNullOrEmpty(f.Gender))

            {

                cum.Gender = f.Gender;

                AppendCrumb(sb, f.Gender, cum);

            }



            if (f.Scent > 0)

            {

                int id = f.Scent;

                string name = db.ScentGroups.Where(x => x.ScentGroupId == id).Select(x => x.Name).FirstOrDefault();

                if (name != null) { cum.Scent = id; AppendCrumb(sb, name, cum); }

            }



            if (f.Brand > 0)

            {

                int id = f.Brand;

                string name = db.Brands.Where(x => x.BrandId == id).Select(x => x.BrandName).FirstOrDefault();

                if (name != null) { cum.Brand = id; AppendCrumb(sb, name, cum); }

            }



            if (f.Conc > 0)

            {

                int id = f.Conc;

                string name = db.Concentrations.Where(x => x.ConcentrationId == id).Select(x => x.Name).FirstOrDefault();

                if (name != null) { cum.Conc = id; AppendCrumb(sb, name, cum); }

            }



            if (!string.IsNullOrEmpty(f.Q))

            {

                cum.Q = f.Q;

                AppendCrumb(sb, "Tìm: \"" + f.Q + "\"", cum);

            }



            return sb.ToString();

        }



        private static void AppendCrumb(StringBuilder sb, string label, ReturnHelper.Filters cum)

        {

            sb.Append("<li class='breadcrumb-item'><a href='"

                + HttpUtility.HtmlAttributeEncode(ReturnHelper.ProductsUrl(cum)) + "'>"

                + HttpUtility.HtmlEncode(label) + "</a></li>");

        }



        private static string BuildStock(ProductVariant v)

        {

            if (v == null) return "<div id='pdStock' class='pd-stock out'>Chưa có dung tích để bán</div>";

            if (v.Stock <= 0) return "<div id='pdStock' class='pd-stock out'>Hết hàng</div>";

            if (v.Stock <= 5) return "<div id='pdStock' class='pd-stock ok'>Chỉ còn " + v.Stock + " sản phẩm</div>";

            return "<div id='pdStock' class='pd-stock ok'>Còn hàng</div>";

        }



        /// <summary>Nút chọn dung tích. Dùng radio HTML thường để đọc bằng Request.Form["variant"].</summary>

        private static string BuildVariants(System.Collections.Generic.List<ProductVariant> variants, ProductVariant current)

        {

            var sb = new StringBuilder();

            foreach (var v in variants)

            {

                bool soldOut = v.Stock <= 0;

                bool isCurrent = current != null && v.VariantId == current.VariantId;



                sb.Append("<input type='radio' class='btn-check' name='variant' id='var" + v.VariantId + "' value='" + v.VariantId + "'"

                    + " data-price-text='" + HttpUtility.HtmlAttributeEncode(ShopHelper.Money(v.Price)) + "'"

                    + " data-stock='" + v.Stock + "' autocomplete='off'" + (isCurrent ? " checked" : "") + " />");

                sb.Append("<label class='pd-variant" + (soldOut ? " is-out" : "") + "' for='var" + v.VariantId + "'>" + v.VolumeMl + "ML</label>");

            }

            return sb.ToString();

        }



        private string BuildInfo(int brandId, string brand, string conc, string scent, string gender)

        {

            var sb = new StringBuilder();

            sb.Append("<div class='pd-info'><div class='pd-info-title'><i class='bi bi-droplet-half me-1'></i>Thông tin sản phẩm</div><dl class='pd-info-grid'>");



            sb.Append("<div><dt>Thương hiệu</dt><dd><a href='" + HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Products.aspx?brand=" + brandId)) + "'>"

                + HttpUtility.HtmlEncode(brand) + "</a></dd></div>");

            sb.Append("<div><dt>Nồng độ</dt><dd>" + HttpUtility.HtmlEncode(conc) + "</dd></div>");

            sb.Append("<div><dt>Nhóm hương</dt><dd>" + HttpUtility.HtmlEncode(scent) + "</dd></div>");

            sb.Append("<div><dt>Giới tính</dt><dd>" + HttpUtility.HtmlEncode(gender) + "</dd></div>");



            sb.Append("</dl></div>");

            return sb.ToString();

        }



        // =====================================================================

        //  HAI NÚT MUA

        // =====================================================================



        protected void btnAdd_Click(object sender, EventArgs e)

        {

            Buy(false);

        }



        protected void btnBuy_Click(object sender, EventArgs e)

        {

            Buy(true);

        }



        private void Buy(bool buyNow)

        {

            // Chặn ở phía server: admin không được mua / thêm giỏ hàng
            if (AuthHelper.IsAdmin(Session))
            {
                ShowMsg("danger", "Tài khoản quản trị viên chỉ được xem sản phẩm, không thể mua hàng.");
                return;
            }

            // Giỏ hàng lưu theo tài khoản -> chưa đăng nhập thì chuyển sang đăng nhập, xong quay lại đúng sản phẩm này

            if (!AuthHelper.IsLoggedIn(Session))

            {

                string back = "~/ProductDetail.aspx?id=" + _productId + RetSuffix("&");

                Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(back), false);

                Context.ApplicationInstance.CompleteRequest();

                return;

            }



            int variantId = ToInt(Request.Form["variant"]);

            int qty = ToInt(txtQty.Text);

            if (qty < 1) qty = 1;

            if (qty > ShopHelper.MaxQtyPerLine) qty = ShopHelper.MaxQtyPerLine;



            // MUA NGAY: chỉ mua đúng món đang xem, không thêm vào giỏ hàng

            if (buyNow)

            {

                string buyError = ShopHelper.CheckBuyNow(_productId, variantId, qty);

                if (buyError != null)

                {

                    ShowMsg("danger", HttpUtility.HtmlEncode(buyError));

                    return;

                }



                Response.Redirect("~/Checkout.aspx?buy=" + variantId + "&qty=" + qty + RetSuffix("&"), false);

                Context.ApplicationInstance.CompleteRequest();

                return;

            }



            // THÊM VÀO GIỎ HÀNG

            string error = ShopHelper.AddToCart(ShopHelper.CurrentUserId(Session), _productId, variantId, qty);

            if (error != null)

            {

                ShowMsg("danger", HttpUtility.HtmlEncode(error));

                return;

            }



            // Chuyển trang sau khi ghi để F5 không thêm sản phẩm lần nữa

            Response.Redirect("~/ProductDetail.aspx?id=" + _productId + "&added=1" + RetSuffix("&"), false);

            Context.ApplicationInstance.CompleteRequest();

        }



        // =====================================================================

        //  TIỆN ÍCH

        // =====================================================================



        /// <summary>Thêm tham số ret (nếu có) vào địa chỉ. sep là "?" hoặc "&amp;".</summary>

        private string RetSuffix(string sep)

        {

            return _retQuery == "" ? "" : sep + ReturnHelper.Key + "=" + HttpUtility.UrlEncode(_retQuery);

        }



        /// <summary>htmlText phải là HTML an toàn (nội dung động phải được HtmlEncode trước khi truyền vào).</summary>

        private void ShowMsg(string type, string htmlText)

        {

            litMsg.Text = "<div class='alert alert-" + type + "' role='alert'>" + htmlText + "</div>";

        }



        private static int ToInt(string s)

        {

            int n;

            return int.TryParse(s, out n) && n > 0 ? n : 0;

        }

    }

}

