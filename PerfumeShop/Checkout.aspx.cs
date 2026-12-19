using System;

using System.Collections.Generic;

using System.Linq;

using System.Text.RegularExpressions;

using System.Web;

using PerfumeShop.Helpers;



namespace PerfumeShop

{

    /// <summary>

    /// Trang thanh toán: hiện giỏ hàng của tài khoản đang đăng nhập + form nhận hàng.

    /// COD và chuyển khoản QR đi chung một luồng. Bấm "Đặt hàng" sẽ tạo đơn "Chờ xác nhận",

    /// trừ kho, xóa giỏ rồi chuyển sang OrderSuccess.aspx. Admin xác nhận/hủy ở Admin/Orders.aspx.

    /// </summary>

    public partial class Checkout : System.Web.UI.Page

    {

        // Chế độ "Mua ngay": Checkout.aspx?buy=<VariantId>&qty=<số lượng> -> chỉ mua món này, không đụng giỏ hàng

        private int _buyVariantId, _buyQty;

        protected bool BuyNowMode { get { return _buyVariantId > 0; } }



        // Bộ lọc danh sách sản phẩm mà khách đã xem (ret), để quay lại đúng danh sách

        private ReturnHelper.Filters _ret;

        private string _retQuery;

        protected string ListUrl { get; private set; }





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

            _ret = ReturnHelper.Parse(Request.QueryString[ReturnHelper.Key]);

            _retQuery = ReturnHelper.Build(_ret);

            ListUrl = HttpUtility.HtmlAttributeEncode(ReturnHelper.ProductsUrl(_ret));



            // Admin không mua hàng -> đưa về trang quản trị
            if (AuthHelper.IsAdmin(Session))
            {
                Response.Redirect(AuthHelper.AdminHome, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!AuthHelper.IsLoggedIn(Session))

            {

                // Đăng nhập xong quay lại đúng trang thanh toán (kèm buy/qty/ret)

                Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), false);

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

                if (Request.QueryString["qr"] == "expired")

                {

                    litMsg.Text = "<div class='alert alert-warning' role='alert'>Phiên thanh toán QR đã hết hạn. Vui lòng đặt hàng lại.</div>";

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

                    txtPhone.Text = PhoneHelper.Normalize(u.Phone);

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

                            Url = HttpUtility.HtmlAttributeEncode(ReturnHelper.DetailUrl(b.ProductId, _retQuery)),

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

                    Url = HttpUtility.HtmlAttributeEncode(ReturnHelper.DetailUrl(r.ProductId, _retQuery)),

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

        //  ĐẶT HÀNG (COD hoặc QR)

        // =====================================================================



        protected void btnPlaceOrder_Click(object sender, EventArgs e)

        {

            string name = txtName.Text.Trim();

            string phone = PhoneHelper.Normalize(txtPhone.Text);

            string address = txtAddress.Text.Trim();

            string note = txtNote.Text.Trim();



            if (name.Length < 2) { ShowError("Vui lòng nhập họ và tên người nhận."); return; }

            if (!PhoneHelper.IsValid(phone)) { ShowError(PhoneHelper.ErrorText); return; }

            if (address.Length < 5) { ShowError("Vui lòng nhập địa chỉ nhận hàng đầy đủ."); return; }



            int uid = ShopHelper.CurrentUserId(Session);



            // ----- Thanh toán bằng mã QR: chuyển sang trang quét mã, đơn chỉ được tạo khi khách xác nhận đã chuyển khoản -----

            if (rblPayment.SelectedValue == ShopHelper.PAY_QR)

            {

                var lines = LoadLines();

                if (lines.Count == 0) { ShowError("Giỏ hàng của bạn đang trống."); return; }



                var bad = lines.FirstOrDefault(l => l.OverStock);

                if (bad != null)

                {

                    ShowError("Sản phẩm \"" + bad.Name + " " + bad.VolumeMl + "ml\" chỉ còn " + bad.Stock + " sản phẩm.");

                    return;

                }



                Session[ShopHelper.PendingKey] = new PendingCheckout

                {

                    Name = name,

                    Phone = phone,

                    Address = address,

                    Note = note,

                    BuyVariantId = _buyVariantId,

                    BuyQty = _buyQty,

                    Reference = "PS" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant(),

                    CreatedAt = DateTime.Now

                };



                Response.Redirect("~/QrPayment.aspx" + (_retQuery == "" ? "" : "?" + ReturnHelper.Key + "=" + HttpUtility.UrlEncode(_retQuery)), false);

                Context.ApplicationInstance.CompleteRequest();

                return;

            }



            // ----- Thanh toán khi nhận hàng (COD): tạo đơn ngay -----

            int orderId;

            string error = ShopHelper.PlaceOrder(uid, name, phone, address, note, ShopHelper.PAY_COD, _buyVariantId, _buyQty, out orderId);



            if (error != null)

            {

                ShowError(error);

                LoadCart(); // hiện lại giỏ theo dữ liệu mới nhất

                return;

            }



            Response.Redirect("~/OrderSuccess.aspx?id=" + orderId + (_retQuery == "" ? "" : "&" + ReturnHelper.Key + "=" + HttpUtility.UrlEncode(_retQuery)), false);

            Context.ApplicationInstance.CompleteRequest();

        }



        // =====================================================================

        //  XÓA SẢN PHẨM KHỎI GIỎ HÀNG

        // =====================================================================



        protected void rptItems_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)

        {

            // "Mua ngay" không dùng giỏ hàng nên không có nút xóa

            if (e.CommandName != "RemoveItem" || BuyNowMode) return;



            int variantId;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out variantId)) return;



            int uid = ShopHelper.CurrentUserId(Session);

            using (var db = new PerfumeShopDBEntities())

            {

                // Lọc theo UserId: khách chỉ xóa được món trong giỏ của chính mình

                var item = db.CartItems.FirstOrDefault(c => c.UserId == uid && c.VariantId == variantId);

                if (item != null)

                {

                    db.CartItems.Remove(item);

                    db.SaveChanges();

                }

            }



            // Nạp lại giỏ để hiện đúng sau khi xóa; không chuyển trang để khách không mất thông tin vừa nhập

            LoadCart();

            litMsg.Text = "<div class='alert alert-success' role='alert'>Đã xóa sản phẩm khỏi giỏ hàng.</div>";

        }



        private void ShowError(string text)

        {

            litMsg.Text = "<div class='alert alert-danger' role='alert'>" + HttpUtility.HtmlEncode(text) + "</div>";

        }

    }

}

