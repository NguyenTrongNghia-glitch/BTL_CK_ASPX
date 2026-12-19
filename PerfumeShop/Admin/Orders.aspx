<%@ Page Title="Đơn hàng - PerfumeShop Admin" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="PerfumeShop.Admin.Orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .gv-pager table { margin: .75rem auto; }
        .gv-pager td a, .gv-pager td span {
            display: inline-block; padding: .3rem .65rem; margin: 0 2px;
            border: 1px solid #dee2e6; border-radius: .375rem;
            text-decoration: none; color: #0d6efd; background: #fff;
        }
        .gv-pager td span { background: #0d6efd; color: #fff; border-color: #0d6efd; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Literal ID="litMsg" runat="server"></asp:Literal>
    <asp:HiddenField ID="hfOrderId" runat="server" Value="0" />

    <!-- ===================== DANH SÁCH ĐƠN ===================== -->
    <asp:Panel ID="pnlList" runat="server">

        <h4 class="mb-4">Quản lý đơn hàng</h4>

        <!-- Việc cần xử lý -->
        <div class="row g-3 mb-3">
            <div class="col-6 col-lg-3">
                <div class="card border-0 shadow-sm">
                    <div class="card-body py-3">
                        <div class="text-muted small">Chờ xác nhận</div>
                        <div class="fs-4 fw-bold text-warning"><asp:Literal ID="litPending" runat="server"></asp:Literal></div>
                    </div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="card border-0 shadow-sm">
                    <div class="card-body py-3">
                        <div class="text-muted small">Yêu cầu hủy</div>
                        <div class="fs-4 fw-bold text-danger"><asp:Literal ID="litCancelReq" runat="server"></asp:Literal></div>
                    </div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="card border-0 shadow-sm">
                    <div class="card-body py-3">
                        <div class="text-muted small">Chờ xác nhận thanh toán</div>
                        <div class="fs-4 fw-bold text-info"><asp:Literal ID="litDelivered" runat="server"></asp:Literal></div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Bộ lọc -->
        <div class="card border-0 shadow-sm mb-3">
            <div class="card-body">
                <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnFilter">
                    <div class="row g-2">
                        <div class="col-12 col-md-5">
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Tìm theo mã đơn, tên người nhận, số điện thoại..."></asp:TextBox>
                        </div>
                        <div class="col-12 col-md-3">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-12 col-md-4 d-flex gap-2">
                            <asp:Button ID="btnFilter" runat="server" Text="Lọc" CssClass="btn btn-dark flex-fill" OnClick="btnFilter_Click" />
                            <asp:Button ID="btnReset" runat="server" Text="Đặt lại" CssClass="btn btn-outline-secondary flex-fill" OnClick="btnReset_Click" />
                        </div>
                    </div>

                    <div class="row g-2 mt-1 align-items-end">
                        <div class="col-6 col-md-3">
                            <label class="form-label small text-muted mb-1" for="<%= txtFrom.ClientID %>">Từ ngày</label>
                            <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-6 col-md-3">
                            <label class="form-label small text-muted mb-1" for="<%= txtTo.ClientID %>">Đến ngày</label>
                            <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                    </div>

                    <div class="d-flex flex-wrap gap-2 mt-3">
                        <span class="small text-muted align-self-center">Chọn nhanh:</span>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="today">Hôm nay</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="d7">7 ngày qua</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="d30">30 ngày qua</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="thisMonth">Tháng này</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="lastMonth">Tháng trước</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="thisYear">Năm nay</button>
                    </div>
                </asp:Panel>
            </div>
        </div>

        <!-- Bảng đơn hàng -->
        <div class="card border-0 shadow-sm">
            <div class="table-responsive">
                <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="false" DataKeyNames="OrderId"
                    CssClass="table table-hover align-middle mb-0" GridLines="None"
                    AllowPaging="true" PageSize="10"
                    OnPageIndexChanging="gvOrders_PageIndexChanging"
                    OnRowCommand="gvOrders_RowCommand"
                    EmptyDataText="Không có đơn hàng nào.">
                    <HeaderStyle CssClass="table-light" />
                    <PagerStyle CssClass="gv-pager" HorizontalAlign="Center" />
                    <EmptyDataRowStyle CssClass="text-center text-muted" />
                    <Columns>
                        <asp:TemplateField HeaderText="Mã đơn">
                            <ItemTemplate><span class="fw-semibold">#<%# Eval("OrderId") %></span></ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Ngày đặt">
                            <ItemTemplate><%# Dt(Eval("OrderDate")) %></ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Người nhận">
                            <ItemTemplate>
                                <div class="fw-semibold"><%#: Eval("ReceiverName") %></div>
                                <div class="small text-muted"><%#: Eval("Phone") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Tổng tiền">
                            <ItemTemplate><%# Vnd(Eval("TotalAmount")) %></ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Thanh toán">
                            <ItemTemplate><%#: Eval("PaymentMethod") %></ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <span class="badge <%# StatusClass(Eval("Status")) %>"><%#: Eval("Status") %></span>
                                <%# ReasonHtml(Eval("Status"), Eval("CancelReason")) %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="ViewOrder" CommandArgument='<%# Eval("OrderId") %>'
                                    CssClass="btn btn-sm btn-outline-primary" ToolTip="Xem chi tiết"><i class="bi bi-eye"></i></asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="ConfirmOrder" CommandArgument='<%# Eval("OrderId") %>'
                                    CssClass="btn btn-sm btn-success" ToolTip="Xác nhận đơn" Visible='<%# IsPending(Eval("Status")) %>'
                                    OnClientClick="return confirm('Xác nhận đơn hàng này?');"><i class="bi bi-check-lg"></i> Xác nhận</asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="CancelOrder" CommandArgument='<%# Eval("OrderId") %>'
                                    CssClass="btn btn-sm btn-danger" ToolTip="Đồng ý yêu cầu hủy" Visible='<%# IsCancelReq(Eval("Status")) %>'
                                    OnClientClick="return confirm('Đồng ý yêu cầu của khách và hủy đơn hàng này? Số lượng sản phẩm sẽ được cộng trả kho.');"><i class="bi bi-x-lg"></i> Hủy đơn</asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="RejectCancel" CommandArgument='<%# Eval("OrderId") %>'
                                    CssClass="btn btn-sm btn-outline-secondary" ToolTip="Từ chối yêu cầu hủy" Visible='<%# IsCancelReq(Eval("Status")) %>'
                                    OnClientClick="return confirm('Từ chối yêu cầu hủy? Đơn sẽ quay về Chờ xác nhận.');"><i class="bi bi-arrow-counterclockwise"></i> Từ chối hủy</asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="ConfirmPayment" CommandArgument='<%# Eval("OrderId") %>'
                                    CssClass="btn btn-sm btn-success" ToolTip="Xác nhận thành công (đã thanh toán)" Visible='<%# IsDelivered(Eval("Status")) %>'
                                    OnClientClick="return confirm('Xác nhận đơn đã được thanh toán? Đơn sẽ hoàn thành và được tính vào doanh thu.');"><i class="bi bi-cash-coin"></i> Xác nhận thành công</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>

    <!-- ===================== CHI TIẾT ĐƠN ===================== -->
    <asp:Panel ID="pnlDetail" runat="server" Visible="false">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <h4 class="mb-0"><asp:Literal ID="litDetailTitle" runat="server"></asp:Literal></h4>
            <asp:LinkButton ID="btnBack" runat="server" CssClass="btn btn-outline-secondary" OnClick="btnBack_Click">
                <i class="bi bi-arrow-left me-1"></i> Về danh sách
            </asp:LinkButton>
        </div>

        <div class="row g-3">
            <!-- Sản phẩm trong đơn -->
            <div class="col-12 col-lg-8">
                <div class="card border-0 shadow-sm">
                    <div class="card-header bg-white border-0 pt-3"><h6 class="mb-0">Sản phẩm trong đơn</h6></div>
                    <asp:Repeater ID="rptItems" runat="server">
                        <HeaderTemplate>
                            <div class="table-responsive">
                                <table class="table align-middle mb-0">
                                    <thead class="table-light">
                                        <tr>
                                            <th>Sản phẩm</th>
                                            <th>Dung tích</th>
                                            <th class="text-end">SL</th>
                                            <th class="text-end">Đơn giá</th>
                                            <th class="text-end">Thành tiền</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td class="fw-semibold"><%#: Eval("Name") %></td>
                                <td><%# Eval("VolumeMl") %> ml</td>
                                <td class="text-end"><%# Eval("Quantity") %></td>
                                <td class="text-end"><%# Vnd(Eval("UnitPrice")) %></td>
                                <td class="text-end"><%# Vnd(Eval("LineTotal")) %></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                    </tbody>
                                </table>
                            </div>
                        </FooterTemplate>
                    </asp:Repeater>
                    <div class="card-body border-top d-flex justify-content-between">
                        <span class="fw-semibold">Tổng cộng</span>
                        <span class="fs-5 fw-bold"><asp:Literal ID="litTotal" runat="server"></asp:Literal></span>
                    </div>
                </div>
            </div>

            <!-- Thông tin + hành động -->
            <div class="col-12 col-lg-4">
                <div class="card border-0 shadow-sm">
                    <div class="card-header bg-white border-0 pt-3 d-flex justify-content-between align-items-center">
                        <h6 class="mb-0">Thông tin đơn hàng</h6>
                        <asp:Literal ID="litStatusBadge" runat="server"></asp:Literal>
                    </div>
                    <div class="card-body">
                        <dl class="row mb-0">
                            <dt class="col-5 text-muted fw-normal">Ngày đặt</dt>
                            <dd class="col-7"><asp:Literal ID="litOrderDate" runat="server"></asp:Literal></dd>

                            <dt class="col-5 text-muted fw-normal">Người nhận</dt>
                            <dd class="col-7"><asp:Literal ID="litReceiver" runat="server"></asp:Literal></dd>

                            <dt class="col-5 text-muted fw-normal">Điện thoại</dt>
                            <dd class="col-7"><asp:Literal ID="litPhone" runat="server"></asp:Literal></dd>

                            <dt class="col-5 text-muted fw-normal">Địa chỉ</dt>
                            <dd class="col-7"><asp:Literal ID="litAddress" runat="server"></asp:Literal></dd>

                            <dt class="col-5 text-muted fw-normal">Thanh toán</dt>
                            <dd class="col-7"><asp:Literal ID="litPayment" runat="server"></asp:Literal></dd>

                            <dt class="col-5 text-muted fw-normal">Ghi chú</dt>
                            <dd class="col-7"><asp:Literal ID="litNote" runat="server"></asp:Literal></dd>
                        </dl>

                        <asp:Panel ID="pnlCancelInfo" runat="server" CssClass="alert alert-danger mt-3 mb-0" Visible="false">
                            <div class="fw-semibold mb-1"><asp:Literal ID="litCancelTitle" runat="server"></asp:Literal></div>
                            <div><asp:Literal ID="litCancelReason" runat="server"></asp:Literal></div>
                        </asp:Panel>

                        <div class="d-grid gap-2 mt-3">
                            <asp:LinkButton ID="btnConfirmDetail" runat="server" CssClass="btn btn-success" Visible="false"
                                OnClick="btnConfirmDetail_Click" OnClientClick="return confirm('Xác nhận đơn hàng này?');">
                                <i class="bi bi-check-lg me-1"></i> Xác nhận đơn hàng
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnCancelDetail" runat="server" CssClass="btn btn-danger" Visible="false"
                                OnClick="btnCancelDetail_Click" OnClientClick="return confirm('Đồng ý yêu cầu của khách và hủy đơn hàng này? Số lượng sản phẩm sẽ được cộng trả kho.');">
                                <i class="bi bi-x-lg me-1"></i> Đồng ý hủy đơn
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnRejectDetail" runat="server" CssClass="btn btn-outline-secondary" Visible="false"
                                OnClick="btnRejectDetail_Click" OnClientClick="return confirm('Từ chối yêu cầu hủy? Đơn sẽ quay về Chờ xác nhận.');">
                                <i class="bi bi-arrow-counterclockwise me-1"></i> Từ chối hủy đơn
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnPayDetail" runat="server" CssClass="btn btn-success" Visible="false"
                                OnClick="btnPayDetail_Click" OnClientClick="return confirm('Xác nhận đơn đã được thanh toán? Đơn sẽ hoàn thành và được tính vào doanh thu.');">
                                <i class="bi bi-cash-coin me-1"></i> Xác nhận thành công
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <script>
        (function () {
            // ----- Nút chọn nhanh khoảng thời gian (giống trang Doanh thu) -----
            var fromEl = document.getElementById('<%= txtFrom.ClientID %>');
            var toEl = document.getElementById('<%= txtTo.ClientID %>');
            var filterBtn = document.getElementById('<%= btnFilter.ClientID %>');
            if (!fromEl || !toEl || !filterBtn) return;   // đang xem chi tiết đơn thì không có bộ lọc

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
                today: function () { apply(today, today); },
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
