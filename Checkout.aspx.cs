using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    /// <summary>
    /// Trang thanh toán (KHUNG GIAO DIỆN): hiện giỏ hàng của tài khoản đang đăng nhập + form thông tin nhận hàng.
    /// Phần đặt hàng thật sự (tạo Order, OrderDetail, trừ kho, xóa giỏ) để bạn tự viết trong btnPlaceOrder_Click.
    /// </summary>
    public partial class Checkout : System.Web.UI.Page
    {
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

            if (!IsPostBack)
            {
                PrefillReceiver();
            }

            LoadCart();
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

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            // ============================================================
            //  TODO - BẠN TỰ THÊM LOGIC ĐẶT HÀNG Ở ĐÂY. Gợi ý các bước:
            //  1. Kiểm tra txtName / txtPhone / txtAddress không để trống.
            //  2. var lines = LoadLines(); nếu có dòng l.OverStock thì báo lỗi, dừng lại.
            //  3. Trong một transaction (db.Database.BeginTransaction()):
            //       - tạo Order: UserId, OrderDate = DateTime.Now, ReceiverName, Phone, Address, Note,
            //         TotalAmount = tổng tiền, PaymentMethod = rblPayment.SelectedValue,
            //         Status = "Chờ xác nhận" (đúng chuỗi trang Admin/Orders đang dùng);
            //       - mỗi dòng giỏ -> một OrderDetail (VariantId, Quantity, UnitPrice = giá hiện tại);
            //       - trừ ProductVariant.Stock theo Quantity;
            //       - xóa các CartItems của người dùng này.
            //  4. Chuyển sang trang cảm ơn / lịch sử đơn hàng.
            // ============================================================
            litMsg.Text = "<div class='alert alert-info' role='alert'>Chức năng đặt hàng chưa được cài đặt "
                        + "(hãy thêm logic trong <code>btnPlaceOrder_Click</code> của Checkout.aspx.cs).</div>";
        }
    }
}
