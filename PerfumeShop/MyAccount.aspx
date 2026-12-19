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
                            required="required"></asp:TextBox>
                    </div>

                    <asp:Button ID="btnSave" runat="server" Text="LƯU THAY ĐỔI" CssClass="btn pd-btn-add w-100" OnClick="btnSave_Click" />
                </div>
            </div>

            <!-- ===== LỊCH SỬ MUA HÀNG ===== -->
            <asp:Panel ID="pnlHistory" runat="server" CssClass="col-12 col-lg-8">
                <h2 class="co-box-title">Lịch sử mua hàng</h2>

                <!-- Lọc theo ngày đặt hàng -->
                <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnFilter" CssClass="co-box mb-3">
                    <div class="row g-2 align-items-end">
                        <div class="col-6 col-md-3">
                            <label class="form-label small mb-1" for="<%= txtFrom.ClientID %>">Từ ngày</label>
                            <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control form-control-sm" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-6 col-md-3">
                            <label class="form-label small mb-1" for="<%= txtTo.ClientID %>">Đến ngày</label>
                            <asp:TextBox ID="txtTo" runat="server" CssClass="form-control form-control-sm" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-12 col-md-6 d-flex gap-2">
                            <asp:Button ID="btnFilter" runat="server" Text="Lọc đơn hàng" CssClass="btn btn-dark btn-sm" OnClick="btnFilter_Click" />
                            <asp:Button ID="btnReset" runat="server" Text="Đặt lại" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnReset_Click" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="d-flex flex-wrap gap-2 mt-2">
                        <span class="small text-muted align-self-center">Chọn nhanh:</span>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="d7">7 ngày qua</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="d30">30 ngày qua</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="thisMonth">Tháng này</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="lastMonth">Tháng trước</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="thisYear">Năm nay</button>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlNoOrders" runat="server" Visible="false" CssClass="empty-box">
                    <i class="bi bi-bag"></i>
                    <p class="mb-2"><asp:Literal ID="litNoOrders" runat="server"></asp:Literal></p>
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

                            <asp:Panel runat="server" Visible='<%# (bool)Eval("CanConfirmReceived") %>' CssClass="oh-cancel">
                                <asp:LinkButton runat="server" CssClass="btn btn-sm btn-success" CommandName="ConfirmReceived" CommandArgument='<%# Eval("OrderId") %>'
                                    OnClientClick="return confirm('Bạn đã nhận được hàng và xác nhận đơn này?');"><i class="bi bi-box-seam me-1"></i>Đã nhận hàng</asp:LinkButton>
                            </asp:Panel>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:Literal ID="litPager" runat="server"></asp:Literal>
            </asp:Panel>
        </div>
    </div>

    <script>
        (function () {
            // ----- Nút chọn nhanh khoảng thời gian (giống trang Quản lý đơn hàng của admin) -----
            var fromEl = document.getElementById('<%= txtFrom.ClientID %>');
            var toEl = document.getElementById('<%= txtTo.ClientID %>');
            var filterBtn = document.getElementById('<%= btnFilter.ClientID %>');
            if (!fromEl || !toEl || !filterBtn) return;

            function two(n) { return (n < 10 ? '0' : '') + n; }
            function fmt(d) { return d.getFullYear() + '-' + two(d.getMonth() + 1) + '-' + two(d.getDate()); }
            function apply(from, to) {
                fromEl.value = fmt(from);
                toEl.value = fmt(to);
                filterBtn.click();
            }

            var now = new Date();
            var y = now.getFullYear(), m = now.getMonth(), d = now.getDate();
            var today = new Date(y, m, d);

            var presets = {
                d7: function () { apply(new Date(y, m, d - 6), today); },
                d30: function () { apply(new Date(y, m, d - 29), today); },
                thisMonth: function () { apply(new Date(y, m, 1), today); },
                lastMonth: function () { apply(new Date(y, m - 1, 1), new Date(y, m, 0)); },
                thisYear: function () { apply(new Date(y, 0, 1), today); }
            };

            var buttons = document.querySelectorAll('[data-preset]');
            for (var i = 0; i < buttons.length; i++) {
                buttons[i].addEventListener('click', function () {
                    var fn = presets[this.getAttribute('data-preset')];
                    if (fn) fn();
                });
            }
        })();
    </script>

</asp:Content>
