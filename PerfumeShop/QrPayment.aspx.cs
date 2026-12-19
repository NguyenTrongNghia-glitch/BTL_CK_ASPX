using System;

using System.Text;

using System.Web;

using PerfumeShop.Helpers;



namespace PerfumeShop

{

    /// <summary>

    /// Trang thanh toán bằng mã QR (MÔ PHỎNG): hiện mã QR giả định + thông tin chuyển khoản.

    /// Khi khách bấm "Tôi đã chuyển khoản" thì xem như đã thanh toán thành công và đơn hàng mới được tạo.

    /// Thông tin đặt hàng được giữ tạm trong Session (xem Checkout.aspx.cs), số tiền luôn tính lại từ CSDL.

    /// </summary>

    public partial class QrPayment : System.Web.UI.Page

    {

        // ===== Tài khoản nhận tiền GIẢ ĐỊNH - sau này thay bằng tài khoản thật của cửa hàng =====

        private const string BANK_NAME = "Ngân hàng DEMO";

        private const string ACCOUNT_NO = "0123456789";

        private const string ACCOUNT_NAME = "CONG TY TNHH PERFUMESHOP";

        private const int ExpireMinutes = 15;



        private PendingCheckout _p;



        // Bộ lọc danh sách sản phẩm (ret) để sau khi thanh toán quay lại đúng danh sách

        private string _retQuery;



        /// <summary>Địa chỉ quay lại trang Thanh toán (giữ nguyên chế độ Mua ngay nếu có).</summary>

        protected string BackUrl { get; private set; }



        protected void Page_Load(object sender, EventArgs e)

        {

            _retQuery = ReturnHelper.Build(ReturnHelper.Parse(Request.QueryString[ReturnHelper.Key]));



            // Admin không mua hàng -> đưa về trang quản trị
            if (AuthHelper.IsAdmin(Session))
            {
                Response.Redirect(AuthHelper.AdminHome, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!AuthHelper.IsLoggedIn(Session))

            {

                Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), false);

                Context.ApplicationInstance.CompleteRequest();

                return;

            }



            _p = Session[ShopHelper.PendingKey] as PendingCheckout;



            if (_p == null)

            {

                // Khách bấm "Đã chuyển khoản" hai lần: đơn đã được tạo ở lần đầu -> đưa tới trang thành công

                object last = Session["LastOrderId"];

                if (last != null)

                {

                    Session.Remove("LastOrderId");

                    Go("~/OrderSuccess.aspx?id=" + Convert.ToInt32(last) + RetParam("&"));

                }

                else

                {

                    Go("~/Checkout.aspx" + RetParam("?"));

                }

                return;

            }



            string backQuery = _p.BuyVariantId > 0 ? "buy=" + _p.BuyVariantId + "&qty=" + _p.BuyQty : "";

            if (_retQuery != "") backQuery += (backQuery == "" ? "" : "&") + ReturnHelper.Key + "=" + HttpUtility.UrlEncode(_retQuery);

            BackUrl = ResolveUrl("~/Checkout.aspx" + (backQuery == "" ? "" : "?" + backQuery));



            if (DateTime.Now - _p.CreatedAt > TimeSpan.FromMinutes(ExpireMinutes))

            {

                Session.Remove(ShopHelper.PendingKey);

                Go(BackUrl + (BackUrl.Contains("?") ? "&" : "?") + "qr=expired");

                return;

            }



            // Số tiền tính lại từ CSDL mỗi lần, không tin dữ liệu nào từ trình duyệt

            int uid = ShopHelper.CurrentUserId(Session);

            decimal total = ShopHelper.GetPayableTotal(uid, _p.BuyVariantId, _p.BuyQty);

            if (total <= 0)

            {

                Go("~/Checkout.aspx" + RetParam("?"));

                return;

            }



            RenderPage(total);

        }



        private void RenderPage(decimal total)

        {

            long amount = (long)total;

            string payload = "PERFUMESHOP-DEMO|STK:" + ACCOUNT_NO + "|SOTIEN:" + amount + "|ND:" + _p.Reference;



            litQr.Text = "<div id='qrcode' class='qr-canvas' data-payload='" + HttpUtility.HtmlAttributeEncode(payload) + "'></div>";

            litAmount.Text = ShopHelper.Money(total);

            litExpire.Text = ExpireMinutes.ToString();



            litBank.Text = "<dl class='qr-bank'>"

                + Row("Ngân hàng", BANK_NAME)

                + Row("Số tài khoản", ACCOUNT_NO)

                + Row("Chủ tài khoản", ACCOUNT_NAME)

                + Row("Số tiền", ShopHelper.Money(total))

                + "<div><dt>Nội dung chuyển khoản</dt><dd class='qr-ref'>" + HttpUtility.HtmlEncode(_p.Reference) + "</dd></div>"

                + "</dl>";



            var sb = new StringBuilder("<dl class='qr-bank'>");

            sb.Append(Row("Người nhận", _p.Name));

            sb.Append(Row("Số điện thoại", _p.Phone));

            sb.Append(Row("Địa chỉ", _p.Address));

            if (!string.IsNullOrWhiteSpace(_p.Note)) sb.Append(Row("Ghi chú", _p.Note));

            sb.Append("</dl>");

            litReceiver.Text = sb.ToString();

        }



        // =====================================================================

        //  KHÁCH BẤM "TÔI ĐÃ CHUYỂN KHOẢN"  ->  xem như thanh toán thành công

        // =====================================================================



        protected void btnPaid_Click(object sender, EventArgs e)

        {

            if (_p == null) return; // Page_Load đã chuyển hướng đi nơi khác



            int uid = ShopHelper.CurrentUserId(Session);

            int orderId;

            string error = ShopHelper.PlaceOrder(uid, _p.Name, _p.Phone, _p.Address, _p.Note,

                                                 ShopHelper.PAY_QR, _p.BuyVariantId, _p.BuyQty, out orderId);



            if (error != null)

            {

                litMsg.Text = "<div class='alert alert-danger' role='alert'>" + HttpUtility.HtmlEncode(error)

                            + " Vui lòng <a class='alert-link' href='" + BackUrl + "'>quay lại chỉnh sửa đơn hàng</a>.</div>";

                btnPaid.Enabled = false;

                return;

            }



            Session.Remove(ShopHelper.PendingKey);

            Session["LastOrderId"] = orderId;



            Response.Redirect("~/OrderSuccess.aspx?id=" + orderId + RetParam("&"), false);

            Context.ApplicationInstance.CompleteRequest();

        }



        // =====================================================================

        //  TIỆN ÍCH

        // =====================================================================



        /// <summary>Thêm tham số ret (nếu có). sep là "?" hoặc "&amp;".</summary>

        private string RetParam(string sep)

        {

            return _retQuery == "" ? "" : sep + ReturnHelper.Key + "=" + HttpUtility.UrlEncode(_retQuery);

        }



        private void Go(string url)

        {

            Response.Redirect(url, false);

            Context.ApplicationInstance.CompleteRequest();

        }



        private static string Row(string label, string value)

        {

            return "<div><dt>" + HttpUtility.HtmlEncode(label) + "</dt><dd>" + HttpUtility.HtmlEncode(value ?? "") + "</dd></div>";

        }

    }

}

