<%@ Page Title="Trang cá nhân - PerfumeShop" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyAccount.aspx.cs" Inherits="PerfumeShop.MyAccount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="~/Content/product-detail.css" rel="stylesheet" runat="server" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container py-4">

        <nav aria-label="breadcrumb">
            <ol class="breadcrumb small">
                <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a></li>
                <li class="breadcrumb-item active" aria-current="page">Trang cá nhân</li>
            </ol>
        </nav>

        <h1 class="h3 mb-3 co-title">Trang cá nhân</h1>

        <asp:Literal ID="litMsg" runat="server"></asp:Literal>

        <div class="row g-4">

            <!-- ===== THÔNG TIN CÁ NHÂN ===== -->
            <div class="col-12 col-lg-4">
                <div class="co-box side-sticky">
                    <h2 class="co-box-title">Thông tin cá nhân</h2>

                    <div class="mb-3">
                        <label class="form-label">Tên đăng nhập</label>
                        <div class="form-control-plaintext fw-semibold"><asp:Literal ID="litUsername" runat="server"></asp:Literal></div>
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="<%= txtFullName.ClientID %>">Họ và tên</label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="<%= txtEmail.ClientID %>">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="100" TextMode="Email"></asp:TextBox>
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="<%= txtPhone.ClientID %>">Số điện thoại</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="20" TextMode="Phone"
                            required="required" placeholder="0912345678"></asp:TextBox>
                    </div>

                    <asp:Button ID="btnSave" runat="server" Text="LƯU THAY ĐỔI" CssClass="btn pd-btn-add w-100" OnClick="btnSave_Click" />
                </div>
            </div>

            <!-- ===== LỊCH SỬ MUA HÀNG ===== -->
            <div class="col-12 col-lg-8">
                <h2 class="co-box-title">Lịch sử mua hàng</h2>

                <asp:Panel ID="pnlNoOrders" runat="server" Visible="false" CssClass="empty-box">
                    <i class="bi bi-bag"></i>
                    <p class="mb-2">Bạn chưa có đơn hàng nào.</p>
                    <a class="btn btn-dark btn-sm" href="<%= ResolveUrl("~/Products.aspx") %>">Mua sắm ngay</a>
                </asp:Panel>

                <asp:Repeater ID="rptOrders" runat="server" OnItemCommand="rptOrders_ItemCommand">
                    <ItemTemplate>
                        <div class="co-box oh-card">
                            <div class="oh-head">
                                <div>
                                    <strong>Đơn #<%# Eval("OrderId") %></strong>
                                    <span class="text-muted small ms-2"><%#: Eval("DateText") %></span>
                                </div>
                                <span class='badge <%# Eval("BadgeClass") %>'><%#: Eval("Status") %></span>
                            </div>

                            <%# Eval("ItemsHtml") %>

                            <div class="oh-foot">
                                <div class="small text-muted">
                                    Người nhận: <%#: Eval("Receiver") %><br />
                                    Thanh toán: <%#: Eval("PaymentText") %>
                                </div>
                                <div class="oh-total">Tổng: <strong><%#: Eval("TotalText") %></strong></div>
                            </div>

                            <%# Eval("NoteHtml") %>

                            <%# Eval("InvoiceHtml") %>

                            <asp:Panel runat="server" Visible='<%# (bool)Eval("CanRequestCancel") %>' CssClass="oh-cancel">
                                <button type="button" class="btn btn-sm btn-outline-danger" data-bs-toggle="collapse" data-bs-target='#cancel<%# Eval("OrderId") %>'>Yêu cầu hủy đơn</button>
                                <div class="collapse mt-2" id='cancel<%# Eval("OrderId") %>'>
                                    <label class="form-label small">Lý do hủy</label>
                                    <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-select form-select-sm mb-2">
                                        <asp:ListItem>Đặt nhầm sản phẩm</asp:ListItem>
                                        <asp:ListItem>Muốn đổi địa chỉ hoặc số điện thoại nhận hàng</asp:ListItem>
                                        <asp:ListItem>Muốn đổi dung tích hoặc số lượng</asp:ListItem>
                                        <asp:ListItem>Tìm được giá tốt hơn</asp:ListItem>
                                        <asp:ListItem>Không còn nhu cầu mua</asp:ListItem>
                                        <asp:ListItem>Lý do khác</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:LinkButton runat="server" CssClass="btn btn-sm btn-danger" CommandName="RequestCancel" CommandArgument='<%# Eval("OrderId") %>'
                                        OnClientClick="return confirm('Gửi yêu cầu hủy đơn hàng này?');">Gửi yêu cầu hủy</asp:LinkButton>
                                </div>
                            </asp:Panel>

                            <asp:Panel runat="server" Visible='<%# (bool)Eval("CanDelete") %>' CssClass="oh-cancel">
                                <asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="DeleteOrder" CommandArgument='<%# Eval("OrderId") %>'
                                    OnClientClick="return confirm('Xóa đơn hàng này khỏi lịch sử của bạn?');"><i class="bi bi-trash me-1"></i>Xóa đơn</asp:LinkButton>
                            </asp:Panel>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:Literal ID="litPager" runat="server"></asp:Literal>
            </div>
        </div>
    </div>

</asp:Content>
