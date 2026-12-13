<%@ Page Title="Thanh toán chuyển khoản - PerfumeShop" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="QrPayment.aspx.cs" Inherits="PerfumeShop.QrPayment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container py-4" style="max-width: 940px;">

        <nav aria-label="breadcrumb">
            <ol class="breadcrumb small">
                <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a></li>
                <li class="breadcrumb-item"><a href="<%= BackUrl %>">Thanh toán</a></li>
                <li class="breadcrumb-item active" aria-current="page">Chuyển khoản QR</li>
            </ol>
        </nav>

        <h1 class="h3 mb-3 co-title">Thanh toán chuyển khoản</h1>

       

        <asp:Literal ID="litMsg" runat="server"></asp:Literal>

        <div class="row g-4">

            <!-- ===== MÃ QR ===== -->
            <div class="col-12 col-md-5">
                <div class="co-box text-center">
                    <h2 class="co-box-title">Quét mã để thanh toán</h2>
                    <asp:Literal ID="litQr" runat="server"></asp:Literal>
                    <div class="qr-amount"><asp:Literal ID="litAmount" runat="server"></asp:Literal></div>
                    <div class="small text-muted mt-1">Mã có hiệu lực trong <asp:Literal ID="litExpire" runat="server"></asp:Literal> phút</div>
                </div>
            </div>

            <!-- ===== THÔNG TIN ===== -->
            <div class="col-12 col-md-7">
                <div class="co-box">
                    <h2 class="co-box-title">Thông tin chuyển khoản</h2>
                    <asp:Literal ID="litBank" runat="server"></asp:Literal>

                    <h2 class="co-box-title mt-4">Thông tin nhận hàng</h2>
                    <asp:Literal ID="litReceiver" runat="server"></asp:Literal>

                    <asp:Button ID="btnPaid" runat="server" Text="TÔI ĐÃ CHUYỂN KHOẢN" CssClass="btn pd-btn-add w-100 mt-3"
                        OnClick="btnPaid_Click" UseSubmitBehavior="false" OnClientClick="this.disabled = true; this.value = 'ĐANG XỬ LÝ...';" />
                    <a class="btn btn-link w-100 mt-1" href="<%= BackUrl %>">&larr; Quay lại chỉnh sửa đơn hàng</a>
                </div>
            </div>
        </div>
    </div>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/qrcodejs/1.0.0/qrcode.min.js"></script>
    <script>
        (function () {
            var el = document.getElementById('qrcode');
            if (!el) return;
            if (window.QRCode) {
                new QRCode(el, {
                    text: el.getAttribute('data-payload'),
                    width: 220,
                    height: 220,
                    colorDark: '#1f2430',
                    colorLight: '#ffffff',
                    correctLevel: QRCode.CorrectLevel.M
                });
            } else {
                el.textContent = 'Không tải được thư viện tạo mã QR (cần kết nối Internet).';
            }
        })();
    </script>

</asp:Content>
