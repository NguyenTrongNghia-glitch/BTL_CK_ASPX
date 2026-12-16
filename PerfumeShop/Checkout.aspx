<%@ Page Title="Thanh toán - PerfumeShop" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="PerfumeShop.Checkout" %>



<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <link href="~/Content/product-detail.css" rel="stylesheet" runat="server" />

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">



    <div class="container py-4">



        <nav aria-label="breadcrumb">

            <ol class="breadcrumb small">

                <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a></li>

                <li class="breadcrumb-item active" aria-current="page">Thanh toán</li>

            </ol>

        </nav>



        <h1 class="h3 mb-3 co-title">Thanh toán</h1>



        <asp:Literal ID="litMsg" runat="server"></asp:Literal>



        <!-- Giỏ hàng trống -->

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty-box">

            <i class="bi bi-bag"></i>

            <p class="mb-2">Giỏ hàng của bạn đang trống.</p>

            <a class="btn btn-dark btn-sm" href="<%= ListUrl %>">Tiếp tục mua sắm</a>

        </asp:Panel>



        <asp:Panel ID="pnlCheckout" runat="server">

            <div class="row g-4">



                <!-- ===== THÔNG TIN NHẬN HÀNG ===== -->

                <div class="col-12 col-lg-7">

                    <div class="co-box">

                        <h2 class="co-box-title">Thông tin nhận hàng</h2>



                        <div class="mb-3">

                            <label class="form-label" for="<%= txtName.ClientID %>">Họ và tên người nhận</label>

                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>

                        </div>

                        <div class="mb-3">

                            <label class="form-label" for="<%= txtPhone.ClientID %>">Số điện thoại</label>

                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>

                        </div>

                        <div class="mb-3">

                            <label class="form-label" for="<%= txtAddress.ClientID %>">Địa chỉ nhận hàng</label>

                            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>

                        </div>

                        <div class="mb-3">

                            <label class="form-label" for="<%= txtNote.ClientID %>">Ghi chú (không bắt buộc)</label>

                            <asp:TextBox ID="txtNote" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="250"></asp:TextBox>

                        </div>



                        <h2 class="co-box-title mt-4">Phương thức thanh toán</h2>

                        <asp:RadioButtonList ID="rblPayment" runat="server" CssClass="co-payment" RepeatLayout="Flow">

                            <asp:ListItem Value="COD" Selected="True">Thanh toán khi nhận hàng (COD)</asp:ListItem>

                            <asp:ListItem Value="QR">Chuyển khoản qua mã QR</asp:ListItem>

                        </asp:RadioButtonList>

                    </div>

                </div>



                <!-- ===== TÓM TẮT ĐƠN HÀNG ===== -->

                <div class="col-12 col-lg-5">

                    <div class="co-box">

                        <h2 class="co-box-title">Đơn hàng của bạn</h2>



                        <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">

                            <ItemTemplate>

                                <div class="co-line">

                                    <a class="co-thumb" href='<%# Eval("Url") %>'><%# Eval("ImgHtml") %></a>

                                    <div class="co-line-info">

                                        <div class="co-line-brand"><%#: Eval("Brand") %></div>

                                        <a class="co-line-name" href='<%# Eval("Url") %>'><%#: Eval("Name") %></a>

                                        <div class="co-line-meta"><%# Eval("VolumeMl") %>ml &times; <%# Eval("Quantity") %></div>

                                        <%# (bool)Eval("OverStock") ? "<div class='co-line-warn'>Kho chỉ còn " + Eval("Stock") + " sản phẩm</div>" : "" %>

                                        <asp:LinkButton runat="server" CssClass="co-remove" CommandName="RemoveItem" CommandArgument='<%# Eval("VariantId") %>'

                                            Visible='<%# !BuyNowMode %>' OnClientClick="return confirm('Xóa sản phẩm này khỏi giỏ hàng?');"><i class="bi bi-trash me-1"></i>Xóa</asp:LinkButton>

                                    </div>

                                    <div class="co-line-total"><%#: Eval("LineTotalText") %></div>

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>



                        <div class="co-sum">

                            <span>Tạm tính</span>

                            <span><asp:Literal ID="litSubtotal" runat="server"></asp:Literal></span>

                        </div>

                        <div class="co-sum">

                            <span>Phí vận chuyển</span>

                            <span class="text-muted">Chưa tính</span>

                        </div>

                        <div class="co-sum co-sum-total">

                            <span>Tổng cộng</span>

                            <span><asp:Literal ID="litTotal" runat="server"></asp:Literal></span>

                        </div>



                        <asp:Button ID="btnPlaceOrder" runat="server" Text="ĐẶT HÀNG" CssClass="btn pd-btn-add w-100 mt-3" OnClick="btnPlaceOrder_Click" />

                        <a class="btn btn-link w-100 mt-1" href="<%= ListUrl %>">&larr; Tiếp tục mua sắm</a>

                    </div>

                </div>



            </div>

        </asp:Panel>

    </div>



</asp:Content>

