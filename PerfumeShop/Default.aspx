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

    <!-- ===== 2. BA Ô DANH MỤC ===== -->
    <section class="container section">
        <div class="section-head">
            <h2>Mua theo giới tính</h2>
            <p>Chọn dòng nước hoa phù hợp với phong cách của bạn</p>
        </div>

        <div class="row g-3 g-lg-4">
            <div class="col-12 col-md-4">
                <a class="cat-tile cat-men" href="<%= ResolveUrl("~/Products.aspx?gender=Nam") %>">
                    <span class="cat-icon"><i class="bi bi-gender-male"></i></span>
                    <span class="cat-name">Nước hoa Nam</span>
                    <span class="cat-count"><asp:Literal ID="litCountNam" runat="server"></asp:Literal></span>
                    <span class="cat-link">Xem ngay <i class="bi bi-arrow-right"></i></span>
                </a>
            </div>
            <div class="col-12 col-md-4">
                <a class="cat-tile cat-women" href="<%= ResolveUrl("~/Products.aspx?gender=" + HttpUtility.UrlEncode("Nữ")) %>">
                    <span class="cat-icon"><i class="bi bi-gender-female"></i></span>
                    <span class="cat-name">Nước hoa Nữ</span>
                    <span class="cat-count"><asp:Literal ID="litCountNu" runat="server"></asp:Literal></span>
                    <span class="cat-link">Xem ngay <i class="bi bi-arrow-right"></i></span>
                </a>
            </div>
            <div class="col-12 col-md-4">
                <a class="cat-tile cat-unisex" href="<%= ResolveUrl("~/Products.aspx?gender=Unisex") %>">
                    <span class="cat-icon"><i class="bi bi-gender-ambiguous"></i></span>
                    <span class="cat-name">Nước hoa Unisex</span>
                    <span class="cat-count"><asp:Literal ID="litCountUnisex" runat="server"></asp:Literal></span>
                    <span class="cat-link">Xem ngay <i class="bi bi-arrow-right"></i></span>
                </a>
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

    <!-- ===== 4. ĐĂNG KÝ NHẬN ƯU ĐÃI ===== -->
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

</asp:Content>
