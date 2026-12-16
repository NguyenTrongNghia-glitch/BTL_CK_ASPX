<%@ Page Title="Đặt hàng thành công - PerfumeShop" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderSuccess.aspx.cs" Inherits="PerfumeShop.OrderSuccess" %>



<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <link href="~/Content/product-detail.css" rel="stylesheet" runat="server" />

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">



    <div class="container py-5" style="max-width: 760px;">



        <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="empty-box">

            <i class="bi bi-search"></i>

            <p class="mb-2">Không tìm thấy đơn hàng này.</p>

            <a class="btn btn-dark btn-sm" href="<%= ResolveUrl("~/Default.aspx") %>">Về trang chủ</a>

        </asp:Panel>



        <asp:Panel ID="pnlOk" runat="server">

            <div class="os-head text-center">

                <div class="os-check"><i class="bi bi-check-lg"></i></div>

                <h1 class="co-title h2 mb-2">Đặt hàng thành công!</h1>

                <p class="mb-1">Mã đơn hàng của bạn: <strong>#<asp:Literal ID="litOrderId" runat="server"></asp:Literal></strong></p>

                <p class="text-muted">Cửa hàng sẽ sớm xác nhận đơn và liên hệ với bạn qua số điện thoại đã cung cấp.</p>

            </div>



            <div class="co-box mt-4">

                <h2 class="co-box-title">Thông tin đơn hàng</h2>

                <asp:Literal ID="litInfo" runat="server"></asp:Literal>



                <h2 class="co-box-title mt-4">Sản phẩm</h2>

                <asp:Literal ID="litItems" runat="server"></asp:Literal>



                <div class="co-sum co-sum-total">

                    <span>Tổng cộng</span>

                    <span><asp:Literal ID="litTotal" runat="server"></asp:Literal></span>

                </div>

            </div>



            <asp:Literal ID="litInvoice" runat="server"></asp:Literal>



            <div class="text-center mt-4">

                <a class="btn pd-btn-add px-4" href="<%= ListUrl %>">TIẾP TỤC MUA SẮM</a>

            </div>

        </asp:Panel>

    </div>



</asp:Content>

