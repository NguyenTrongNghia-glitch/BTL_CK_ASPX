<%@ Page Title="Chi tiết sản phẩm - PerfumeShop" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetail.aspx.cs" Inherits="PerfumeShop.ProductDetail" %>



<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <link href="~/Content/product-detail.css" rel="stylesheet" runat="server" />

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">



    <div class="container py-4">



        <nav aria-label="breadcrumb">

            <ol class="breadcrumb small">

                <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a></li>

                <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/Products.aspx") %>">Sản phẩm</a></li>

                <asp:Literal ID="litFilterCrumbs" runat="server"></asp:Literal>

                <li class="breadcrumb-item active" aria-current="page"><asp:Literal ID="litCrumb" runat="server"></asp:Literal></li>

            </ol>

        </nav>



        <!-- Không có sản phẩm / sản phẩm đã ẩn -->

        <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="empty-box">

            <i class="bi bi-search"></i>

            <p class="mb-2">Không tìm thấy sản phẩm này.</p>

            <a class="btn btn-dark btn-sm" href="<%= ResolveUrl("~/Products.aspx") %>">Xem tất cả sản phẩm</a>

        </asp:Panel>



        <asp:Panel ID="pnlDetail" runat="server">



            <asp:Literal ID="litMsg" runat="server"></asp:Literal>



            <div class="row g-4 g-lg-5">



                <!-- ===== ẢNH ===== -->

                <div class="col-12 col-md-6">

                    <div class="pd-image">

                        <asp:Literal ID="litImage" runat="server"></asp:Literal>

                    </div>

                </div>



                <!-- ===== THÔNG TIN + MUA HÀNG ===== -->

                <div class="col-12 col-md-6">

                    <div class="pd-brand"><asp:Literal ID="litBrand" runat="server"></asp:Literal></div>

                    <h1 class="pd-name"><asp:Literal ID="litName" runat="server"></asp:Literal></h1>

                    <div class="pd-price" id="pdPrice"><asp:Literal ID="litPrice" runat="server"></asp:Literal></div>

                    <asp:Literal ID="litStock" runat="server"></asp:Literal>



                    <div class="pd-label">Dung tích</div>

                    <div class="pd-variants">

                        <asp:Literal ID="litVariants" runat="server"></asp:Literal>

                    </div>



                    <asp:Panel ID="pnlBuy" runat="server">
                    <div class="pd-buy">

                        <div class="qty-box">

                            <button type="button" class="qty-btn" data-step="-1" aria-label="Giảm">&minus;</button>

                            <asp:TextBox ID="txtQty" runat="server" CssClass="qty-input" Text="1" MaxLength="2" inputmode="numeric"></asp:TextBox>

                            <button type="button" class="qty-btn" data-step="1" aria-label="Tăng">+</button>

                        </div>

                        <asp:Button ID="btnAdd" runat="server" Text="THÊM VÀO GIỎ HÀNG" CssClass="btn pd-btn-add" OnClick="btnAdd_Click" />

                    </div>



                    <asp:Button ID="btnBuy" runat="server" Text="MUA NGAY" CssClass="btn pd-btn-buy" OnClick="btnBuy_Click" />
                    </asp:Panel>

                    <asp:Panel ID="pnlAdminNote" runat="server" Visible="false">
                        <div class="alert alert-secondary mt-3" role="alert">
                            <i class="bi bi-shield-lock me-1"></i>Bạn đang xem bằng tư cách quản trị viên
                        </div>
                    </asp:Panel>



                    <div class="pd-hotline">

                        <i class="bi bi-telephone me-1"></i>HOTLINE TƯ VẤN <strong>0900 000 000</strong> (9:00 - 22:00)

                    </div>



                    <asp:Literal ID="litInfo" runat="server"></asp:Literal>

                </div>

            </div>



            <asp:Literal ID="litDesc" runat="server"></asp:Literal>



        </asp:Panel>

    </div>



    <script>

        (function () {

            var radios = document.querySelectorAll('input[name="variant"]');

            var priceEl = document.getElementById('pdPrice');

            var stockEl = document.getElementById('pdStock');

            var qty = document.querySelector('.qty-input') || { value: '1', addEventListener: function () { } };

            var buttons = document.querySelectorAll('.pd-btn-add, .pd-btn-buy');

            if (!priceEl) return;



            function current() {

                for (var i = 0; i < radios.length; i++) if (radios[i].checked) return radios[i];

                return null;

            }

            function maxQty() {

                var r = current();

                var s = r ? parseInt(r.getAttribute('data-stock'), 10) : 0;

                return Math.max(0, Math.min(s || 0, 99));

            }

            function clamp() {

                var m = maxQty();

                var v = parseInt(qty.value, 10);

                if (isNaN(v) || v < 1) v = 1;

                if (m > 0 && v > m) v = m;

                qty.value = v;

            }

            function refresh() {

                var r = current();

                if (r) {

                    var s = parseInt(r.getAttribute('data-stock'), 10) || 0;

                    priceEl.textContent = r.getAttribute('data-price-text');

                    if (stockEl) {

                        stockEl.className = 'pd-stock ' + (s > 0 ? 'ok' : 'out');

                        stockEl.textContent = s <= 0 ? 'Hết hàng' : (s <= 5 ? 'Chỉ còn ' + s + ' sản phẩm' : 'Còn hàng');

                    }

                }

                clamp();

                var off = maxQty() === 0;

                for (var i = 0; i < buttons.length; i++) buttons[i].disabled = off;

            }



            for (var i = 0; i < radios.length; i++) radios[i].addEventListener('change', refresh);



            var steps = document.querySelectorAll('.qty-btn');

            for (var j = 0; j < steps.length; j++) {

                steps[j].addEventListener('click', function () {

                    var v = parseInt(qty.value, 10);

                    if (isNaN(v)) v = 1;

                    qty.value = v + parseInt(this.getAttribute('data-step'), 10);

                    clamp();

                });

            }

            qty.addEventListener('input', function () { qty.value = qty.value.replace(/[^0-9]/g, ''); });

            qty.addEventListener('blur', clamp);



            refresh();

        })();

    </script>



</asp:Content>

