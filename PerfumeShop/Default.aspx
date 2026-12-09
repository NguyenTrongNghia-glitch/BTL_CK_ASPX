<%@ Page Title="PerfumeShop - Nước hoa chính hãng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PerfumeShop.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ===== 1. BANNER LỚN (Bootstrap carousel) =====
         Muốn dùng ảnh thật: thêm style="background-image:url('...')" vào thẻ .hero-slide
         (ảnh nên rộng khoảng 1920x650, đặt trong Content/images/banners). -->
    <section id="heroCarousel" class="carousel slide hero" data-bs-ride="carousel" data-bs-interval="5000">
        <div class="carousel-indicators">
            <button type="button" data-bs-target="#heroCarousel" data-bs-slide-to="0" class="active" aria-label="Banner 1"></button>
            <button type="button" data-bs-target="#heroCarousel" data-bs-slide-to="1" aria-label="Banner 2"></button>
            <button type="button" data-bs-target="#heroCarousel" data-bs-slide-to="2" aria-label="Banner 3"></button>
        </div>

        <div class="carousel-inner">
            <div class="carousel-item active">
                <div class="hero-slide hero-1">
                    <div class="container">
                        <div class="hero-text">
                            <span class="hero-eyebrow">Bộ sưu tập mới</span>
                            <h2>Tìm mùi hương<br />thuộc về bạn</h2>
                            <p>Hàng trăm mùi hương chính hãng từ các thương hiệu nổi tiếng thế giới.</p>
                            <a class="btn btn-hero" href="<%= ResolveUrl("~/Products.aspx") %>">Khám phá ngay</a>
                        </div>
                    </div>
                </div>
            </div>

            <div class="carousel-item">
                <div class="hero-slide hero-2">
                    <div class="container">
                        <div class="hero-text">
                            <span class="hero-eyebrow">Hương thơm nổi bật</span>
                            <h2>Tinh tế trong<br />từng nốt hương</h2>
                            <p>Từ Eau de Toilette tươi mát đến Parfum đậm sâu, chọn nồng độ hợp với bạn.</p>
                            <a class="btn btn-hero" href="<%= ResolveUrl("~/Products.aspx?sort=desc") %>">Xem hàng cao cấp</a>
                        </div>
                    </div>
                </div>
            </div>

            <div class="carousel-item">
                <div class="hero-slide hero-3">
                    <div class="container">
                        <div class="hero-text">
                            <span class="hero-eyebrow">Quà tặng ý nghĩa</span>
                            <h2>Gói quà &amp; tư vấn<br />hoàn toàn miễn phí</h2>
                            <p>Chọn một món quà để lại dấu ấn trong trí nhớ của người nhận.</p>
                            <a class="btn btn-hero" href="<%= ResolveUrl("~/Products.aspx?sort=new") %>">Xem hàng mới về</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <button class="carousel-control-prev" type="button" data-bs-target="#heroCarousel" data-bs-slide="prev">
            <span class="carousel-control-prev-icon" aria-hidden="true"></span>
            <span class="visually-hidden">Trước</span>
        </button>
        <button class="carousel-control-next" type="button" data-bs-target="#heroCarousel" data-bs-slide="next">
            <span class="carousel-control-next-icon" aria-hidden="true"></span>
            <span class="visually-hidden">Sau</span>
        </button>
    </section>

    <!-- ===== NƯỚC HOA NAM (dải trượt: mỗi trang 4 sản phẩm, tự chuyển sau 4 giây) ===== -->
    <section id="nam" class="gender-section gs-paper">
        <div class="container section">
            <div class="gs-center-head">
                <span class="gs-no">No. 01</span>
                <h2>NƯỚC HOA NAM</h2>
                <span class="gs-count"><asp:Literal ID="litCountNam" runat="server"></asp:Literal></span>
            </div>

            <div id="carNam" class="carousel slide gs-carousel" data-gs-carousel="1" data-bs-interval="4000" data-bs-pause="hover">
                <div class="carousel-inner">
                    <asp:Repeater ID="rptNam" runat="server">
                        <ItemTemplate>
                            <div class='carousel-item<%# (bool)Eval("IsFirst") ? " active" : "" %>'>
                                <div class="row g-3 g-lg-4 row-cols-2 row-cols-lg-4">
                                    <asp:Repeater ID="rptNamItems" runat="server" DataSource='<%# Eval("Items") %>'>
                                        <ItemTemplate>
                                            <div class="col">
                                                <a class="p-card p-card-link" href='<%# Eval("Url") %>'>
                                                    <div class="p-img"><%# Eval("ImgHtml") %></div>
                                                    <div class="p-body">
                                                        <div class="p-brand"><%#: Eval("Brand") %></div>
                                                        <div class="p-name"><%#: Eval("Name") %></div>
                                                        <div class="p-meta"><%#: Eval("Gender") %><%# Eval("Volumes") %></div>
                                                        <div class="p-price"><%#: Eval("PriceText") %></div>
                                                    </div>
                                                </a>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Literal ID="litNavNam" runat="server"></asp:Literal>
            </div>

            <asp:Panel ID="pnlEmptyNam" runat="server" Visible="false" CssClass="empty-box">
                <i class="bi bi-droplet-half"></i>
                <p class="mb-0 mt-2">Chưa có sản phẩm trong nhóm này.</p>
            </asp:Panel>

            <div class="text-center mt-4">
                <a class="btn btn-outline-gold" href="<%= ResolveUrl("~/Products.aspx?gender=Nam") %>">Xem tất cả nước hoa nam</a>
            </div>
        </div>
    </section>

    <!-- ===== NƯỚC HOA NỮ (dải trượt: mỗi trang 4 sản phẩm, tự chuyển sau 4 giây) ===== -->
    <section id="nu" class="gender-section gs-paper">
        <div class="container section">
            <div class="gs-center-head">
                <span class="gs-no">No. 02</span>
                <h2>NƯỚC HOA NỮ</h2>
                <span class="gs-count"><asp:Literal ID="litCountNu" runat="server"></asp:Literal></span>
            </div>

            <div id="carNu" class="carousel slide gs-carousel" data-gs-carousel="1" data-bs-interval="4000" data-bs-pause="hover">
                <div class="carousel-inner">
                    <asp:Repeater ID="rptNu" runat="server">
                        <ItemTemplate>
                            <div class='carousel-item<%# (bool)Eval("IsFirst") ? " active" : "" %>'>
                                <div class="row g-3 g-lg-4 row-cols-2 row-cols-lg-4">
                                    <asp:Repeater ID="rptNuItems" runat="server" DataSource='<%# Eval("Items") %>'>
                                        <ItemTemplate>
                                            <div class="col">
                                                <a class="p-card p-card-link" href='<%# Eval("Url") %>'>
                                                    <div class="p-img"><%# Eval("ImgHtml") %></div>
                                                    <div class="p-body">
                                                        <div class="p-brand"><%#: Eval("Brand") %></div>
                                                        <div class="p-name"><%#: Eval("Name") %></div>
                                                        <div class="p-meta"><%#: Eval("Gender") %><%# Eval("Volumes") %></div>
                                                        <div class="p-price"><%#: Eval("PriceText") %></div>
                                                    </div>
                                                </a>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Literal ID="litNavNu" runat="server"></asp:Literal>
            </div>

            <asp:Panel ID="pnlEmptyNu" runat="server" Visible="false" CssClass="empty-box">
                <i class="bi bi-droplet-half"></i>
                <p class="mb-0 mt-2">Chưa có sản phẩm trong nhóm này.</p>
            </asp:Panel>

            <div class="text-center mt-4">
                <a class="btn btn-outline-gold" href="<%= ResolveUrl("~/Products.aspx?gender=" + HttpUtility.UrlEncode("Nữ")) %>">Xem tất cả nước hoa nữ</a>
            </div>
        </div>
    </section>

    <!-- ===== NƯỚC HOA UNISEX (dải trượt: mỗi trang 4 sản phẩm, tự chuyển sau 4 giây) ===== -->
    <section id="unisex" class="gender-section gs-paper">
        <div class="container section">
            <div class="gs-center-head">
                <span class="gs-no">No. 03</span>
                <h2>NƯỚC HOA UNISEX</h2>
                <span class="gs-count"><asp:Literal ID="litCountUnisex" runat="server"></asp:Literal></span>
            </div>

            <div id="carUnisex" class="carousel slide gs-carousel" data-gs-carousel="1" data-bs-interval="4000" data-bs-pause="hover">
                <div class="carousel-inner">
                    <asp:Repeater ID="rptUnisex" runat="server">
                        <ItemTemplate>
                            <div class='carousel-item<%# (bool)Eval("IsFirst") ? " active" : "" %>'>
                                <div class="row g-3 g-lg-4 row-cols-2 row-cols-lg-4">
                                    <asp:Repeater ID="rptUnisexItems" runat="server" DataSource='<%# Eval("Items") %>'>
                                        <ItemTemplate>
                                            <div class="col">
                                                <a class="p-card p-card-link" href='<%# Eval("Url") %>'>
                                                    <div class="p-img"><%# Eval("ImgHtml") %></div>
                                                    <div class="p-body">
                                                        <div class="p-brand"><%#: Eval("Brand") %></div>
                                                        <div class="p-name"><%#: Eval("Name") %></div>
                                                        <div class="p-meta"><%#: Eval("Gender") %><%# Eval("Volumes") %></div>
                                                        <div class="p-price"><%#: Eval("PriceText") %></div>
                                                    </div>
                                                </a>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Literal ID="litNavUnisex" runat="server"></asp:Literal>
            </div>

            <asp:Panel ID="pnlEmptyUnisex" runat="server" Visible="false" CssClass="empty-box">
                <i class="bi bi-droplet-half"></i>
                <p class="mb-0 mt-2">Chưa có sản phẩm trong nhóm này.</p>
            </asp:Panel>

            <div class="text-center mt-4">
                <a class="btn btn-outline-gold" href="<%= ResolveUrl("~/Products.aspx?gender=Unisex") %>">Xem tất cả nước hoa unisex</a>
            </div>
        </div>
    </section>

    <!-- ===== 3. VÌ SAO CHỌN CHÚNG TÔI ===== -->
    <section class="why-section">
        <div class="container section">
            <div class="section-head">
                <h2>Vì sao chọn PerfumeShop</h2>
                <p>Trải nghiệm mua sắm an tâm từ lúc chọn hương đến khi nhận hàng</p>
            </div>

            <div class="row g-4">
                <div class="col-6 col-lg-3">
                    <div class="why-item">
                        <div class="why-icon"><i class="bi bi-patch-check"></i></div>
                        <h3>Chính hãng 100%</h3>
                        <p>Sản phẩm nhập từ nguồn uy tín, có nguồn gốc rõ ràng.</p>
                    </div>
                </div>
                <div class="col-6 col-lg-3">
                    <div class="why-item">
                        <div class="why-icon"><i class="bi bi-arrow-repeat"></i></div>
                        <h3>Đổi trả trong 7 ngày</h3>
                        <p>Đổi sản phẩm dễ dàng nếu hàng lỗi hoặc không đúng mô tả.</p>
                    </div>
                </div>
                <div class="col-6 col-lg-3">
                    <div class="why-item">
                        <div class="why-icon"><i class="bi bi-gift"></i></div>
                        <h3>Gói quà &amp; tư vấn</h3>
                        <p>Miễn phí gói quà và tư vấn chọn mùi hương phù hợp.</p>
                    </div>
                </div>
                <div class="col-6 col-lg-3">
                    <div class="why-item">
                        <div class="why-icon"><i class="bi bi-truck"></i></div>
                        <h3>Giao hàng toàn quốc</h3>
                        <p>Miễn phí vận chuyển cho đơn hàng từ 1.000.000 ₫.</p>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- ===== 5. GIỚI THIỆU NGẮN (bấm Xem thêm / Rút gọn) ===== -->
    <section class="container section pt-0">
        <div class="about-box">
            <h2>PerfumeShop - địa chỉ nước hoa chính hãng</h2>
            <p>Nước hoa là cách thể hiện cá tính và phong cách riêng của mỗi người. Một mùi hương phù hợp giúp bạn tự tin hơn và để lại ấn tượng khó quên với người đối diện.</p>

            <div class="collapse" id="aboutMore">
                <h3>Phân loại theo nồng độ</h3>
                <ul>
                    <li><strong>Parfum / Extrait de Parfum:</strong> nồng độ tinh dầu cao nhất, lưu hương lâu, thường bán dung tích nhỏ.</li>
                    <li><strong>Eau de Parfum (EDP):</strong> đậm và bám lâu, dùng được cả trong nhà lẫn ngoài trời.</li>
                    <li><strong>Eau de Toilette (EDT):</strong> nhẹ nhàng, thanh thoát, giá dễ tiếp cận.</li>
                    <li><strong>Eau de Cologne / Eau Fraiche:</strong> rất nhẹ, hợp thời tiết nóng và không gian hẹp.</li>
                </ul>
                <h3>Các nhóm hương phổ biến</h3>
                <p>Floral (hoa cỏ), Woody (gỗ), Citrus (cam chanh), Fruity (trái cây), Gourmand (ngọt), Oriental (phương Đông), Aquatic (biển)... Bạn có thể lọc theo nhóm hương và nồng độ ngay trong trang <a href="<%= ResolveUrl("~/Products.aspx") %>">Sản phẩm</a>.</p>
            </div>

            <button class="btn btn-link about-toggle" type="button" data-bs-toggle="collapse" data-bs-target="#aboutMore" aria-expanded="false" aria-controls="aboutMore">
                <span class="when-closed">Xem thêm <i class="bi bi-chevron-down"></i></span>
                <span class="when-open">Rút gọn <i class="bi bi-chevron-up"></i></span>
            </button>
        </div>
    </section>

    <!-- ===== 6. ĐĂNG KÝ NHẬN ƯU ĐÃI ===== -->
    <section class="newsletter">
        <div class="container">
            <div class="row align-items-center g-3">
                <div class="col-12 col-lg-6">
                    <h2>Đăng ký nhận ưu đãi</h2>
                    <p class="mb-0">Nhận thông tin sản phẩm mới và các chương trình khuyến mãi sớm nhất.</p>
                </div>
                <div class="col-12 col-lg-6">
                    <asp:Panel ID="pnlNews" runat="server" DefaultButton="btnSubscribe">
                        <div class="input-group">
                            <asp:TextBox ID="txtNewsEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="100" placeholder="Nhập email của bạn"></asp:TextBox>
                            <asp:Button ID="btnSubscribe" runat="server" Text="Gửi" CssClass="btn btn-gold-solid" OnClick="btnSubscribe_Click" />
                        </div>
                    </asp:Panel>
                    <asp:Literal ID="litNewsMsg" runat="server"></asp:Literal>
                </div>
            </div>
        </div>
    </section>

    <script>
        document.addEventListener("DOMContentLoaded", function () {
            if (!window.bootstrap) return;
            document.querySelectorAll("[data-gs-carousel]").forEach(function (el) {
                // Chỉ tự chuyển khi có từ 2 trang trở lên
                if (el.querySelectorAll(".carousel-item").length > 1) {
                    new bootstrap.Carousel(el, { interval: 4000, ride: "carousel", pause: "hover", touch: true });
                }
            });
        });
    </script>

</asp:Content>
