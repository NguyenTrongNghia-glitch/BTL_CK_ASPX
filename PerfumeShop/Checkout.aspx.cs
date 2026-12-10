using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    /// <summary>
    /// Trang thanh toán: hiện giỏ hàng của tài khoản đang đăng nhập + form nhận hàng.
    /// Hiện chỉ hỗ trợ COD (thanh toán khi nhận hàng). Bấm "Đặt hàng" sẽ tạo đơn "Chờ xác nhận",
    /// trừ kho, xóa giỏ rồi chuyển sang OrderSuccess.aspx. Admin xác nhận/hủy ở Admin/Orders.aspx.
    /// </summary>
    public partial class Checkout : System.Web.UI.Page
    {
        // Phải trùng với chữ mà Admin/Orders.aspx.cs đang dùng
        private const string ST_PENDING = "Chờ xác nhận";
        private const string PAY_COD = "COD";

        // Chế độ "Mua ngay": Checkout.aspx?buy=<VariantId>&qty=<số lượng> -> chỉ mua món này, không đụng giỏ hàng
        private int _buyVariantId, _buyQty;
        private bool BuyNowMode { get { return _buyVariantId > 0; } }

        private static readonly Regex PhoneRx = new Regex(@"^(0|\+84)\d{9,10}$", RegexOptions.Compiled);

        /// <summary>Một dòng trong đơn hàng (public để Repeater đọc được bằng Eval).</summary>
        public sealed class CartLine
        {
            public int VariantId { get; set; }
            public int ProductId { get; set; }
            public string Name { get; set; }
            public string Brand { get; set; }
            public string ImgHtml { get; set; }
            public string Url { get; set; }
            public int VolumeMl { get; set; }
            public int Quantity { get; set; }
            public int Stock { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get { return UnitPrice * Quantity; } }
            public string LineTotalText { get { return ShopHelper.Money(LineTotal); } }
            public bool OverStock { get { return Quantity > Stock; } }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.IsLoggedIn(Session))
            {
                Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode("~/Checkout.aspx"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            ReadBuyNow();

            if (!IsPostBack)
            {
                PrefillReceiver();
                if (BuyNowMode)
                {
                    litMsg.Text = "<div class='alert alert-info' role='alert'>Bạn đang mua nhanh sản phẩm này. Giỏ hàng của bạn không bị thay đổi.</div>";
                }
            }

            LoadCart();
        }

        private void ReadBuyNow()
        {
            int v, q;
            int.TryParse(Request.QueryString["buy"], out v);
            int.TryParse(Request.QueryString["qty"], out q);

            if (v > 0)
            {
                _buyVariantId = v;
                _buyQty = Math.Max(1, Math.Min(q, ShopHelper.MaxQtyPerLine));
            }
        }

        /// <summary>Điền sẵn tên, số điện thoại từ tài khoản để khách đỡ phải gõ.</summary>
        private void PrefillReceiver()
        {
            int uid = ShopHelper.CurrentUserId(Session);
            using (var db = new PerfumeShopDBEntities())
            {
                var u = db.Users.Where(x => x.UserId == uid).Select(x => new { x.FullName, x.Phone }).FirstOrDefault();
                if (u != null)
                {
                    txtName.Text = u.FullName;
                    txtPhone.Text = u.Phone;
                }
            }
        }

        private List<CartLine> LoadLines()
        {
            int uid = ShopHelper.CurrentUserId(Session);
            using (var db = new PerfumeShopDBEntities())
            {
                if (BuyNowMode)
                {
                    var b = db.ProductVariants
                        .Where(v => v.VariantId == _buyVariantId && v.Product.IsActive)
                        .Select(v => new
                        {
                            v.VariantId,
                            v.VolumeMl,
                            v.Price,
                            v.Stock,
                            v.ProductId,
                            Name = v.Product.Name,
                            Brand = v.Product.Brand.BrandName,
                            v.Product.ImageUrl
                        })
                        .FirstOrDefault();

                    var single = new List<CartLine>();
                    if (b != null)
                    {
                        single.Add(new CartLine
                        {
                            VariantId = b.VariantId,
                            ProductId = b.ProductId,
                            Name = b.Name,
                            Brand = b.Brand,
                            ImgHtml = ShopHelper.ImageHtml(b.ImageUrl, b.Name),
                            Url = ResolveUrl("~/ProductDetail.aspx?id=" + b.ProductId),
                            VolumeMl = b.VolumeMl,
                            Quantity = _buyQty,
                            Stock = b.Stock,
                            UnitPrice = b.Price
                        });
                    }
                    return single;
                }

                var rows = db.CartItems
                    .Where(c => c.UserId == uid)
                    .OrderBy(c => c.CreatedAt)
                    .Select(c => new
                    {
                        c.VariantId,
                        c.Quantity,
                        c.ProductVariant.VolumeMl,
                        c.ProductVariant.Price,
                        c.ProductVariant.Stock,
                        c.ProductVariant.ProductId,
                        Name = c.ProductVariant.Product.Name,
                        Brand = c.ProductVariant.Product.Brand.BrandName,
                        c.ProductVariant.Product.ImageUrl
                    })
                    .ToList();

                return rows.Select(r => new CartLine
                {
                    VariantId = r.VariantId,
                    ProductId = r.ProductId,
                    Name = r.Name,
                    Brand = r.Brand,
                    ImgHtml = ShopHelper.ImageHtml(r.ImageUrl, r.Name),
                    Url = ResolveUrl("~/ProductDetail.aspx?id=" + r.ProductId),
                    VolumeMl = r.VolumeMl,
                    Quantity = r.Quantity,
                    Stock = r.Stock,
                    UnitPrice = r.Price
                }).ToList();
            }
        }

        private void LoadCart()
        {
            var lines = LoadLines();

            pnlEmpty.Visible = lines.Count == 0;
            pnlCheckout.Visible = lines.Count > 0;

            rptItems.DataSource = lines;
            rptItems.DataBind();

            decimal total = lines.Sum(l => l.LineTotal);
            litSubtotal.Text = ShopHelper.Money(total);
            litTotal.Text = ShopHelper.Money(total);
        }

        // =====================================================================
        //  ĐẶT HÀNG (COD)
        // =====================================================================

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = Regex.Replace(txtPhone.Text ?? "", @"[\s.\-]", "");
            string address = txtAddress.Text.Trim();
            string note = txtNote.Text.Trim();

            if (name.Length < 2) { ShowError("Vui lòng nhập họ và tên người nhận."); return; }
            if (!PhoneRx.IsMatch(phone)) { ShowError("Số điện thoại không hợp lệ (ví dụ: 0901234567)."); return; }
            if (address.Length < 5) { ShowError("Vui lòng nhập địa chỉ nhận hàng đầy đủ."); return; }

            int orderId;
            string error = PlaceOrder(ShopHelper.CurrentUserId(Session), name, phone, address, note, out orderId);

            if (error != null)
            {
                ShowError(error);
                LoadCart(); // hiện lại giỏ theo dữ liệu mới nhất
                return;
            }

            Response.Redirect("~/OrderSuccess.aspx?id=" + orderId, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        /// <summary>
        /// Tạo đơn trong một transaction: kiểm tra kho, trừ kho, tạo Order + OrderDetail, xóa giỏ.
        /// Trả về null nếu thành công, ngược lại trả về nội dung lỗi (transaction tự hoàn tác).
        /// </summary>
        private string PlaceOrder(int userId, string name, string phone, string address, string note, out int orderId)
        {
            orderId = 0;

            using (var db = new PerfumeShopDBEntities())
            using (var tx = db.Database.BeginTransaction())
            {
                // Nguồn hàng: "Mua ngay" -> đúng 1 món; ngược lại -> toàn bộ giỏ hàng
                var items = new List<KeyValuePair<ProductVariant, int>>();
                List<CartItem> cart = null;

                if (BuyNowMode)
                {
                    var bv = db.ProductVariants.Include(x => x.Product).FirstOrDefault(x => x.VariantId == _buyVariantId);
                    if (bv == null) return "Sản phẩm không tồn tại.";
                    items.Add(new KeyValuePair<ProductVariant, int>(bv, _buyQty));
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
                    Note = note == "" ? null : note,
                    PaymentMethod = PAY_COD,
                    Status = ST_PENDING
                };

                decimal total = 0;
                foreach (var it in items)
                {
                    var v = it.Key;
                    int qty = it.Value;
                    string label = v.Product.Name + " " + v.VolumeMl + "ml";

                    if (!v.Product.IsActive) return "Sản phẩm \"" + label + "\" hiện không còn bán. Vui lòng xóa khỏi giỏ.";
                    if (v.Stock < qty)
                    {
                        return v.Stock <= 0
                            ? "Sản phẩm \"" + label + "\" đã hết hàng."
                            : "Sản phẩm \"" + label + "\" chỉ còn " + v.Stock + " sản phẩm, bạn đang đặt " + qty + ".";
                    }

                    v.Stock -= qty; // giữ hàng cho đơn này; nếu admin hủy đơn thì hoàn lại kho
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
                if (cart != null) db.CartItems.RemoveRange(cart);   // "Mua ngay" thì giữ nguyên giỏ hàng
                db.SaveChanges();
                tx.Commit();

                orderId = order.OrderId;
                return null;
            }
        }

        private void ShowError(string text)
        {
            litMsg.Text = "<div class='alert alert-danger' role='alert'>" + HttpUtility.HtmlEncode(text) + "</div>";
        }
    }
}
