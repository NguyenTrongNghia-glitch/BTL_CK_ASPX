using System;
using System.Collections.Generic;
using System.Data.Entity;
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

        // Giá trị lưu vào cột Orders.PaymentMethod (cột chỉ dài 10 ký tự, không dấu)
        public const string PAY_COD = "COD";
        public const string PAY_QR = "QR";

        // ===== Trạng thái đơn hàng (lưu trong cột Orders.Status, dài tối đa 30 ký tự) =====
        // Đây là nơi DUY NHẤT định nghĩa chữ trạng thái; các trang khác dùng lại các hằng này.
        //   Chờ xác nhận -> Đang giao -> Đã giao thành công -> Hoàn thành
        //   Chờ xác nhận -> Yêu cầu hủy -> Đã hủy (admin đồng ý) hoặc quay về Chờ xác nhận (admin từ chối)
        public const string ST_PENDING = "Chờ xác nhận";
        public const string ST_CANCEL_REQ = "Yêu cầu hủy";
        public const string ST_SHIPPING = "Đang giao";
        public const string ST_DELIVERED = "Đã giao thành công";
        public const string ST_COMPLETED = "Hoàn thành";
        public const string ST_CANCELLED = "Đã hủy";

        /// <summary>Tất cả trạng thái theo thứ tự hiển thị trong bộ lọc.</summary>
        public static readonly string[] AllStatuses =
            { ST_PENDING, ST_CANCEL_REQ, ST_SHIPPING, ST_DELIVERED, ST_COMPLETED, ST_CANCELLED };

        // Khóa Session lưu thông tin đặt hàng đang chờ thanh toán QR
        public const string PendingKey = "PendingCheckout";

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

        public const string AdminBuyMsg = "Tài khoản quản trị viên chỉ được xem sản phẩm, không thể mua hàng.";

        /// <summary>Kiểm tra trong CSDL: tài khoản này có phải admin không (admin không được mua hàng).</summary>
        public static bool IsAdminUser(int userId)
        {
            if (userId <= 0) return false;
            using (var db = new PerfumeShopDBEntities())
            {
                string role = db.Users.Where(u => u.UserId == userId).Select(u => u.Role).FirstOrDefault();
                return AuthHelper.NormalizeRole(role) == AuthHelper.RoleAdmin;
            }
        }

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

        /// <summary>Chữ hiển thị cho phương thức thanh toán lưu trong CSDL.</summary>
        public static string PaymentText(string method)
        {
            switch ((method ?? "").Trim())
            {
                case PAY_COD: return "Thanh toán khi nhận hàng (COD)";
                case PAY_QR: return "Chuyển khoản QR";
                default: return method ?? "";
            }
        }

        /// <summary>
        /// Số tiền khách phải trả, tính lại từ CSDL (không tin số tiền từ trình duyệt).
        /// buyVariantId > 0: chế độ "Mua ngay" (1 món); ngược lại tính cả giỏ hàng. Trả về 0 nếu giỏ trống hoặc sản phẩm không hợp lệ.
        /// </summary>
        public static decimal GetPayableTotal(int userId, int buyVariantId, int buyQty)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                if (buyVariantId > 0)
                {
                    decimal? price = db.ProductVariants
                        .Where(v => v.VariantId == buyVariantId && v.Product.IsActive)
                        .Select(v => (decimal?)v.Price)
                        .FirstOrDefault();
                    return price == null ? 0 : price.Value * buyQty;
                }

                var rows = db.CartItems
                    .Where(c => c.UserId == userId)
                    .Select(c => new { c.Quantity, c.ProductVariant.Price })
                    .ToList();
                return rows.Sum(r => r.Price * r.Quantity);
            }
        }

        /// <summary>
        /// Tạo đơn hàng trong một transaction: kiểm tra kho, trừ kho, tạo Order + OrderDetail,
        /// xóa giỏ hàng (chỉ khi thanh toán cả giỏ; "Mua ngay" thì giữ nguyên giỏ).
        /// Trả về null nếu thành công, ngược lại trả về nội dung lỗi (transaction tự hoàn tác).
        /// </summary>
        public static string PlaceOrder(int userId, string name, string phone, string address, string note,
                                        string paymentMethod, int buyVariantId, int buyQty, out int orderId)
        {
            orderId = 0;
            if (IsAdminUser(userId)) return AdminBuyMsg;

            using (var db = new PerfumeShopDBEntities())
            using (var tx = db.Database.BeginTransaction())
            {
                // Nguồn hàng: "Mua ngay" -> đúng 1 món; ngược lại -> toàn bộ giỏ hàng
                var items = new List<KeyValuePair<ProductVariant, int>>();
                List<CartItem> cart = null;

                if (buyVariantId > 0)
                {
                    var bv = db.ProductVariants.Include(x => x.Product).FirstOrDefault(x => x.VariantId == buyVariantId);
                    if (bv == null) return "Sản phẩm không tồn tại.";
                    items.Add(new KeyValuePair<ProductVariant, int>(bv, Math.Max(1, buyQty)));
                }
                else
                {
                    cart = db.CartItems
                        .Include(c => c.ProductVariant.Product)
                        .Where(c => c.UserId == userId)
                        .ToList();

                    if (cart.Count == 0) return "Giỏ hàng của bạn đang trống.";
                    foreach (var c in cart) items.Add(new KeyValuePair<ProductVariant, int>(c.ProductVariant, c.Quantity));
                }

                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.Now,
                    ReceiverName = name,
                    Phone = phone,
                    Address = address,
                    Note = string.IsNullOrWhiteSpace(note) ? null : note,
                    PaymentMethod = paymentMethod,
                    Status = ST_PENDING
                };

                decimal total = 0;
                foreach (var it in items)
                {
                    var v = it.Key;
                    int qty = it.Value;
                    string label = v.Product.Name + " " + v.VolumeMl + "ml";

                    if (!v.Product.IsActive) return "Sản phẩm \"" + label + "\" hiện không còn bán. Vui lòng xóa khỏi giỏ.";

                    // Trừ kho NGUYÊN TỬ: chỉ trừ nếu kho còn đủ. Câu lệnh UPDATE khóa dòng trong lúc thực thi,
                    // nên dù hai người đặt cùng lúc thì chỉ một người trừ thành công.
                    int rows = db.Database.ExecuteSqlCommand(
                        "UPDATE ProductVariants SET Stock = Stock - {0} WHERE VariantId = {1} AND Stock >= {0}",
                        qty, v.VariantId);

                    if (rows == 0)
                    {
                        // Lấy số tồn mới nhất để báo cho khách (transaction sẽ được hoàn tác khi thoát khối using)
                        db.Entry(v).Reload();
                        return v.Stock <= 0
                            ? "Sản phẩm \"" + label + "\" vừa hết hàng."
                            : "Sản phẩm \"" + label + "\" chỉ còn " + v.Stock + " sản phẩm, bạn đang đặt " + qty + ".";
                    }

                    // KHÔNG gán v.Stock trong bộ nhớ: nếu gán, EF sẽ ghi đè số tồn đã trừ ở trên.
                    total += v.Price * qty;

                    order.OrderDetails.Add(new OrderDetail
                    {
                        VariantId = v.VariantId,
                        Quantity = qty,
                        UnitPrice = v.Price   // chốt giá tại thời điểm đặt
                    });
                }

                order.TotalAmount = total;
                db.Orders.Add(order);
                if (cart != null) db.CartItems.RemoveRange(cart);
                db.SaveChanges();
                tx.Commit();

                orderId = order.OrderId;
                return null;
            }
        }

        // =====================================================================
        //  CHUYỂN TRẠNG THÁI ĐƠN HÀNG
        //  Mỗi hàm là một câu UPDATE có điều kiện "đang ở đúng trạng thái trước đó" nên:
        //   - mỗi nút chỉ chuyển được sang đúng trạng thái kế tiếp (không nhảy cóc);
        //   - bấm đúp, hoặc admin và khách bấm cùng lúc, thì chỉ một bên thành công.
        //  Trả về null nếu thành công, ngược lại trả về nội dung lỗi để hiện ra.
        //  userId = 0 nghĩa là admin (không ràng buộc chủ đơn); userId > 0 thì chỉ đổi được đơn của chính người đó.
        // =====================================================================

        private const string StaleMsg = "Trạng thái đơn hàng vừa thay đổi (hoặc không tìm thấy đơn). Vui lòng tải lại trang.";

        /// <summary>Admin: Chờ xác nhận -> Đang giao.</summary>
        public static string AdminConfirmOrder(int orderId)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                int n = db.Database.ExecuteSqlCommand(
                    "UPDATE Orders SET Status = {0} WHERE OrderId = {1} AND Status = {2}",
                    ST_SHIPPING, orderId, ST_PENDING);
                return n == 1 ? null : StaleMsg;
            }
        }

        /// <summary>Admin: Yêu cầu hủy -> Đã hủy, đồng thời cộng trả kho đúng một lần (cùng thành công hoặc cùng không xảy ra).</summary>
        public static string AdminApproveCancel(int orderId)
        {
            using (var db = new PerfumeShopDBEntities())
            using (var tx = db.Database.BeginTransaction())
            {
                int n = db.Database.ExecuteSqlCommand(
                    "UPDATE Orders SET Status = {0} WHERE OrderId = {1} AND Status = {2}",
                    ST_CANCELLED, orderId, ST_CANCEL_REQ);
                if (n != 1) return StaleMsg;   // thoát khối using -> transaction tự hoàn tác

                // Cộng trả đúng số lượng của từng dung tích đã đặt
                db.Database.ExecuteSqlCommand(
                    "UPDATE ProductVariants SET Stock = Stock + " +
                    "ISNULL((SELECT SUM(d.Quantity) FROM OrderDetails d WHERE d.OrderId = {0} AND d.VariantId = ProductVariants.VariantId), 0) " +
                    "WHERE VariantId IN (SELECT VariantId FROM OrderDetails WHERE OrderId = {0})",
                    orderId);

                tx.Commit();
                return null;
            }
        }

        /// <summary>Admin: Yêu cầu hủy -> Chờ xác nhận (từ chối hủy, xóa lý do hủy của khách).</summary>
        public static string AdminRejectCancel(int orderId)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                int n = db.Database.ExecuteSqlCommand(
                    "UPDATE Orders SET Status = {0}, CancelReason = NULL WHERE OrderId = {1} AND Status = {2}",
                    ST_PENDING, orderId, ST_CANCEL_REQ);
                return n == 1 ? null : StaleMsg;
            }
        }

        /// <summary>Admin: Đã giao thành công -> Hoàn thành, ghi ngày thanh toán (doanh thu được tính theo ngày này).</summary>
        public static string AdminConfirmPayment(int orderId)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                int n = db.Database.ExecuteSqlCommand(
                    "UPDATE Orders SET Status = {0}, PaidAt = {1} WHERE OrderId = {2} AND Status = {3}",
                    ST_COMPLETED, DateTime.Now, orderId, ST_DELIVERED);
                return n == 1 ? null : StaleMsg;
            }
        }

        /// <summary>Khách: Chờ xác nhận -> Yêu cầu hủy (kèm lý do).</summary>
        public static string CustomerRequestCancel(int userId, int orderId, string reason)
        {
            if (userId <= 0) return StaleMsg;
            using (var db = new PerfumeShopDBEntities())
            {
                int n = db.Database.ExecuteSqlCommand(
                    "UPDATE Orders SET Status = {0}, CancelReason = {1} WHERE OrderId = {2} AND UserId = {3} AND Status = {4}",
                    ST_CANCEL_REQ, reason ?? "", orderId, userId, ST_PENDING);
                return n == 1 ? null : "Đơn hàng này đã được xử lý nên không thể gửi yêu cầu hủy.";
            }
        }

        /// <summary>Khách: Đang giao -> Đã giao thành công (khách bấm "Đã nhận hàng").</summary>
        public static string CustomerConfirmReceived(int userId, int orderId)
        {
            if (userId <= 0) return StaleMsg;
            using (var db = new PerfumeShopDBEntities())
            {
                int n = db.Database.ExecuteSqlCommand(
                    "UPDATE Orders SET Status = {0} WHERE OrderId = {1} AND UserId = {2} AND Status = {3}",
                    ST_DELIVERED, orderId, userId, ST_SHIPPING);
                return n == 1 ? null : "Đơn hàng chưa ở trạng thái đang giao hoặc đã được xác nhận trước đó.";
            }
        }

        /// <summary>
        /// Thêm sản phẩm vào giỏ (cộng dồn nếu dung tích đó đã có trong giỏ).
        /// Trả về null nếu thành công, ngược lại trả về nội dung lỗi để hiện cho khách.
        /// </summary>
        public static string AddToCart(int userId, int productId, int variantId, int quantity)
        {
            if (IsAdminUser(userId)) return AdminBuyMsg;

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

                try
                {
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException)
                {
                    // Bấm đúp: request kia đã thêm dòng này trước (khóa UserId + VariantId)
                    return "Có lỗi khi thêm vào giỏ, vui lòng thử lại.";
                }
                return null;
            }
        }
    }

    /// <summary>
    /// Thông tin đặt hàng đang chờ thanh toán QR, lưu tạm trong Session.
    /// Đơn hàng chỉ được tạo khi khách bấm "Tôi đã chuyển khoản".
    /// </summary>
    [Serializable]
    public sealed class PendingCheckout
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Note { get; set; }
        public int BuyVariantId { get; set; }   // > 0 nếu là "Mua ngay"
        public int BuyQty { get; set; }
        public string Reference { get; set; }   // nội dung chuyển khoản
        public DateTime CreatedAt { get; set; }
    }
}
