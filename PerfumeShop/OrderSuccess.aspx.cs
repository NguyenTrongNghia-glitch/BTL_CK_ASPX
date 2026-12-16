using System;

using System.Linq;

using System.Text;

using System.Web;

using PerfumeShop.Helpers;



namespace PerfumeShop

{

    /// <summary>Trang "Đặt hàng thành công": OrderSuccess.aspx?id=... (chỉ chủ đơn hàng mới xem được).</summary>

    public partial class OrderSuccess : System.Web.UI.Page

    {

        private string _retQuery;                        // bộ lọc danh sách sản phẩm (ret)

        protected string ListUrl { get; private set; }   // nút "Tiếp tục mua sắm" trỏ về đúng danh sách



        protected void Page_Load(object sender, EventArgs e)

        {

            var ret = ReturnHelper.Parse(Request.QueryString[ReturnHelper.Key]);

            _retQuery = ReturnHelper.Build(ret);

            ListUrl = HttpUtility.HtmlAttributeEncode(ReturnHelper.ProductsUrl(ret));



            if (!AuthHelper.IsLoggedIn(Session))

            {

                Response.Redirect("~/Login.aspx", false);

                Context.ApplicationInstance.CompleteRequest();

                return;

            }



            int id;

            int.TryParse(Request.QueryString["id"], out id);

            int uid = ShopHelper.CurrentUserId(Session);



            using (var db = new PerfumeShopDBEntities())

            {

                // Lọc theo UserId để không ai xem được đơn của người khác bằng cách đoán số id

                var o = db.Orders.Where(x => x.OrderId == id && x.UserId == uid).FirstOrDefault();

                if (o == null)

                {

                    pnlOk.Visible = false;

                    pnlNotFound.Visible = true;

                    return;

                }



                litOrderId.Text = o.OrderId.ToString();

                litTotal.Text = ShopHelper.Money(o.TotalAmount);



                litInfo.Text = "<dl class='pd-info-grid'>"

                    + Row("Người nhận", o.ReceiverName)

                    + Row("Số điện thoại", o.Phone)

                    + Row("Địa chỉ", o.Address)

                    + Row("Thanh toán", ShopHelper.PaymentText(o.PaymentMethod))

                    + Row("Trạng thái", o.Status)

                    + (string.IsNullOrWhiteSpace(o.Note) ? "" : Row("Ghi chú", o.Note))

                    + "</dl>";



                var lines = db.OrderDetails

                    .Where(d => d.OrderId == id)

                    .Select(d => new

                    {

                        d.Quantity,

                        d.UnitPrice,

                        d.ProductVariant.VolumeMl,

                        d.ProductVariant.ProductId,

                        Name = d.ProductVariant.Product.Name,

                        Brand = d.ProductVariant.Product.Brand.BrandName,

                        d.ProductVariant.Product.ImageUrl

                    })

                    .ToList();



                var sb = new StringBuilder();

                foreach (var l in lines)

                {

                    sb.Append("<div class='co-line'>");

                    sb.Append("<a class='co-thumb' href='" + HttpUtility.HtmlAttributeEncode(ReturnHelper.DetailUrl(l.ProductId, _retQuery)) + "'>" + ShopHelper.ImageHtml(l.ImageUrl, l.Name) + "</a>");

                    sb.Append("<div class='co-line-info'><div class='co-line-brand'>" + HttpUtility.HtmlEncode(l.Brand) + "</div>");

                    sb.Append("<div class='co-line-name'>" + HttpUtility.HtmlEncode(l.Name) + "</div>");

                    sb.Append("<div class='co-line-meta'>" + l.VolumeMl + "ml &times; " + l.Quantity + "</div></div>");

                    sb.Append("<div class='co-line-total'>" + ShopHelper.Money(l.UnitPrice * l.Quantity) + "</div>");

                    sb.Append("</div>");

                }

                litItems.Text = sb.ToString();



                // Nút tải hóa đơn (PDF / Excel)

                if (InvoiceHelper.CanInvoice(o.Status))

                {

                    string pdf = ResolveUrl("~/InvoiceDownload.ashx?id=" + o.OrderId + "&format=pdf");

                    string xlsx = ResolveUrl("~/InvoiceDownload.ashx?id=" + o.OrderId + "&format=xlsx");



                    litInvoice.Text = "<div class='co-box mt-3 text-center'>"

                        + "<h2 class='co-box-title'>Hóa đơn của bạn</h2>"

                        + "<p class='small text-muted mb-3'>Lưu hóa đơn về máy theo định dạng bạn muốn.</p>"

                        + "<div class='row g-2'>"

                        + "<div class='col-12 col-sm-6'><a class='btn pd-btn-add w-100 text-center' href='" + pdf + "'><i class='bi bi-file-earmark-pdf me-2'></i>TẢI PDF</a></div>"

                        + "<div class='col-12 col-sm-6'><a class='btn pd-btn-buy w-100 text-center' href='" + xlsx + "'><i class='bi bi-file-earmark-excel me-2'></i>TẢI EXCEL</a></div>"

                        + "</div></div>";

                }

            }

        }



        private static string Row(string label, string value)

        {

            return "<div><dt>" + HttpUtility.HtmlEncode(label) + "</dt><dd>" + HttpUtility.HtmlEncode(value ?? "") + "</dd></div>";

        }

    }

}

