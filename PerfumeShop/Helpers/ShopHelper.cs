using System;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace PerfumeShop.Helpers
{
    /// <summary>
    /// Các hàm dùng chung cho phần bán hàng: định dạng tiền, ảnh sản phẩm và giỏ hàng (lưu trong bảng CartItems theo tài khoản).
    /// </summary>
    public static class ShopHelper
    {
        public const int MaxQtyPerLine = 99;

        public static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        public static string Money(decimal d)
        {
            return d.ToString("N0", Vi) + " ₫";
        }

        /// <summary>Thẻ &lt;img&gt; của sản phẩm; nếu chưa có ảnh thì trả về khung trống (cùng cách làm với Products.aspx.cs).</summary>
        public static string ImageHtml(string url, string alt)
        {
            url = (url ?? "").Trim();

            bool absolute = url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                         || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

            if (url == "" || (!absolute && url.Contains(":")))
            {
                return "<div class='p-ph'><i class='bi bi-droplet-half'></i></div>";
            }

            string src = absolute ? url
                       : url.StartsWith("~/") ? VirtualPathUtility.ToAbsolute(url)
                       : url.StartsWith("/") ? url
                       : VirtualPathUtility.ToAbsolute("~/" + url);

            return "<img src='" + HttpUtility.HtmlAttributeEncode(src) + "' alt='" + HttpUtility.HtmlAttributeEncode(alt ?? "") + "' />";
        }

        // =====================================================================
        //  GIỎ HÀNG
        // =====================================================================

        public static int CurrentUserId(HttpSessionState session)
        {
            return AuthHelper.IsLoggedIn(session) ? Convert.ToInt32(session["UserId"]) : 0;
        }

        /// <summary>Tổng số lượng sản phẩm trong giỏ của người đang đăng nhập (khách chưa đăng nhập = 0).</summary>
        public static int CartCount(HttpSessionState session)
        {
            int uid = CurrentUserId(session);
            if (uid == 0) return 0;

            using (var db = new PerfumeShopDBEntities())
            {
                return db.CartItems.Where(c => c.UserId == uid).Sum(c => (int?)c.Quantity) ?? 0;
            }
        }

        /// <summary>
        /// Kiểm tra nhanh cho "Mua ngay" (không đụng tới giỏ hàng). productId = 0 nghĩa là không kiểm tra theo sản phẩm.
        /// Trả về null nếu hợp lệ, ngược lại trả về nội dung lỗi.
        /// </summary>
        public static string CheckBuyNow(int productId, int variantId, int quantity)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var v = db.ProductVariants
                    .Where(x => x.VariantId == variantId && (productId == 0 || x.ProductId == productId))
                    .Select(x => new { x.Stock, x.Product.IsActive })
                    .FirstOrDefault();

                if (v == null || !v.IsActive) return "Sản phẩm không hợp lệ hoặc không còn bán.";
                if (v.Stock <= 0) return "Dung tích này đã hết hàng.";
                if (quantity > v.Stock) return "Kho chỉ còn " + v.Stock + " sản phẩm.";
                return null;
            }
        }

        /// <summary>
        /// Thêm sản phẩm vào giỏ (cộng dồn nếu dung tích đó đã có trong giỏ).
        /// Trả về null nếu thành công, ngược lại trả về nội dung lỗi để hiện cho khách.
        /// </summary>
        public static string AddToCart(int userId, int productId, int variantId, int quantity)
        {
            if (quantity < 1) quantity = 1;

            using (var db = new PerfumeShopDBEntities())
            {
                var variant = db.ProductVariants.FirstOrDefault(v =>
                    v.VariantId == variantId && v.ProductId == productId && v.Product.IsActive);

                if (variant == null) return "Dung tích bạn chọn không hợp lệ.";
                if (variant.Stock <= 0) return "Dung tích này đã hết hàng.";

                var item = db.CartItems.FirstOrDefault(c => c.UserId == userId && c.VariantId == variantId);
                int inCart = item == null ? 0 : item.Quantity;

                if (inCart + quantity > variant.Stock)
                {
                    return inCart > 0
                        ? "Kho chỉ còn " + variant.Stock + " sản phẩm, trong giỏ của bạn đã có " + inCart + "."
                        : "Kho chỉ còn " + variant.Stock + " sản phẩm.";
                }

                if (inCart + quantity > MaxQtyPerLine) return "Mỗi dung tích chỉ mua tối đa " + MaxQtyPerLine + " sản phẩm.";

                if (item == null)
                {
                    db.CartItems.Add(new CartItem
                    {
                        UserId = userId,
                        VariantId = variantId,
                        Quantity = quantity,
                        CreatedAt = DateTime.Now
                    });
                }
                else
                {
                    item.Quantity = inCart + quantity;
                }

                db.SaveChanges();
                return null;
            }
        }
    }
}
