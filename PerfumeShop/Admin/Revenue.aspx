<%@ Page Title="Doanh thu - PerfumeShop Admin" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Revenue.aspx.cs" Inherits="PerfumeShop.Admin.Revenue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-4">Doanh thu</h4>

    <asp:Literal ID="litMsg" runat="server"></asp:Literal>

    <!-- ===== BỘ LỌC ===== -->
    <div class="card border-0 shadow-sm mb-3">
        <div class="card-body">
            <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnView">
                <div class="row g-2 align-items-end">
                    <div class="col-6 col-md-3">
                        <label class="form-label small text-muted mb-1" for="<%= ddlGroup.ClientID %>">Xem theo</label>
                        <asp:DropDownList ID="ddlGroup" runat="server" CssClass="form-select">
                            <asp:ListItem Value="day" Selected="True">Theo ngày</asp:ListItem>
                            <asp:ListItem Value="month">Theo tháng</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-6 col-md-3">
                        <label class="form-label small text-muted mb-1" for="<%= txtFrom.ClientID %>">Từ ngày</label>
                        <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="col-6 col-md-3">
                        <label class="form-label small text-muted mb-1" for="<%= txtTo.ClientID %>">Đến ngày</label>
                        <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="col-6 col-md-3">
                        <asp:Button ID="btnView" runat="server" Text="Xem báo cáo" CssClass="btn btn-dark w-100" OnClick="btnView_Click" />
                    </div>
                </div>

                <div class="d-flex flex-wrap gap-2 mt-3">
                    <span class="small text-muted align-self-center">Chọn nhanh:</span>
                    <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="today">Hôm nay</button>
                    <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="d7">7 ngày qua</button>
                    <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="d30">30 ngày qua</button>
                    <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="thisMonth">Tháng này</button>
                    <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="lastMonth">Tháng trước</button>
                    <button type="button" class="btn btn-sm btn-outline-secondary" data-preset="thisYear">Năm nay (theo tháng)</button>
                </div>
            </asp:Panel>
        </div>
    </div>

    <asp:Panel ID="pnlResult" runat="server">

        <!-- ===== THẺ TỔNG HỢP ===== -->
        <div class="row g-3 mb-3">
            <div class="col-12 col-sm-6 col-xl">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body d-flex align-items-center justify-content-between">
                        <div>
                            <div class="text-muted small">Tổng doanh thu <span class="text-nowrap">(gồm chưa thanh toán)</span></div>
                            <div class="fs-4 fw-bold"><asp:Literal ID="litAllRevenue" runat="server"></asp:Literal></div>
                        </div>
                        <div class="rounded-circle bg-primary bg-opacity-10 text-primary d-flex align-items-center justify-content-center" style="width:52px;height:52px;">
                            <i class="bi bi-cash-stack fs-4"></i>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-6 col-xl">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body d-flex align-items-center justify-content-between">
                        <div>
                            <div class="text-muted small">Doanh thu đã thanh toán</div>
                            <div class="fs-4 fw-bold"><asp:Literal ID="litRevenue" runat="server"></asp:Literal></div>
                        </div>
                        <div class="rounded-circle bg-success bg-opacity-10 text-success d-flex align-items-center justify-content-center" style="width:52px;height:52px;">
                            <i class="bi bi-wallet2 fs-4"></i>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-6 col-xl">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body d-flex align-items-center justify-content-between">
                        <div>
                            <div class="text-muted small">Số đơn đã thanh toán</div>
                            <div class="fs-4 fw-bold"><asp:Literal ID="litOrders" runat="server"></asp:Literal></div>
                        </div>
                        <div class="rounded-circle bg-success bg-opacity-10 text-success d-flex align-items-center justify-content-center" style="width:52px;height:52px;">
                            <i class="bi bi-receipt fs-4"></i>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-6 col-xl">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body d-flex align-items-center justify-content-between">
                        <div>
                            <div class="text-muted small">Sản phẩm bán ra</div>
                            <div class="fs-4 fw-bold"><asp:Literal ID="litItems" runat="server"></asp:Literal></div>
                        </div>
                        <div class="rounded-circle bg-warning bg-opacity-10 text-warning d-flex align-items-center justify-content-center" style="width:52px;height:52px;">
                            <i class="bi bi-bag fs-4"></i>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-6 col-xl">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body d-flex align-items-center justify-content-between">
                        <div>
                            <div class="text-muted small">Trung bình mỗi đơn đã thanh toán</div>
                            <div class="fs-4 fw-bold"><asp:Literal ID="litAvg" runat="server"></asp:Literal></div>
                        </div>
                        <div class="rounded-circle bg-info bg-opacity-10 text-info d-flex align-items-center justify-content-center" style="width:52px;height:52px;">
                            <i class="bi bi-calculator fs-4"></i>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- ===== XUẤT FILE ===== -->
        <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-2">
            <div class="text-muted small">
                <strong>Doanh thu đã thanh toán</strong> chỉ tính đơn Hoàn thành (admin đã xác nhận thanh toán), theo ngày xác nhận thanh toán. <strong>Tổng doanh thu</strong> = đã thanh toán + đơn chưa hoàn thành (chờ xác nhận, đang giao, đã giao thành công), theo ngày đặt hàng.
                <asp:Literal ID="litOther" runat="server"></asp:Literal>
            </div>
            <div class="d-flex gap-2">
                <asp:Literal ID="litExport" runat="server"></asp:Literal>
            </div>
        </div>

        <!-- ===== BIỂU ĐỒ ===== -->
        <div class="card border-0 shadow-sm mb-3">
            <div class="card-body">
                <h6 class="mb-3"><asp:Literal ID="litChartTitle" runat="server"></asp:Literal></h6>
                <div style="position:relative; width:100%; height:420px;">
                    <canvas id="revenueChart"></canvas>
                </div>
            </div>
        </div>

        <!-- ===== BẢNG CHI TIẾT ===== -->
        <div class="card border-0 shadow-sm">
            <div class="card-header bg-white border-0 pt-3">
                <h6 class="mb-0">Chi tiết doanh thu</h6>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <table class="table table-hover align-middle mb-0">
                        <thead class="table-light">
                            <tr>
                                <th><asp:Literal ID="litColName" runat="server"></asp:Literal></th>
                                <th class="text-end">Đơn đã thanh toán</th>
                                <th class="text-end">Sản phẩm bán ra</th>
                                <th class="text-end">Tổng doanh thu</th>
                                <th class="text-end">Doanh thu đã thanh toán</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptRows" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td class="fw-semibold"><%# Eval("Label") %></td>
                                        <td class="text-end"><%# Eval("Orders") %></td>
                                        <td class="text-end"><%# Eval("Items") %></td>
                                        <td class="text-end"><%# Vnd(Eval("AllRevenue")) %></td>
                                        <td class="text-end fw-semibold"><%# Vnd(Eval("Revenue")) %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                        <tfoot>
                            <tr class="table-light fw-bold">
                                <td>Tổng cộng</td>
                                <td class="text-end"><asp:Literal ID="litFootOrders" runat="server"></asp:Literal></td>
                                <td class="text-end"><asp:Literal ID="litFootItems" runat="server"></asp:Literal></td>
                                <td class="text-end"><asp:Literal ID="litFootAllRevenue" runat="server"></asp:Literal></td>
                                <td class="text-end"><asp:Literal ID="litFootRevenue" runat="server"></asp:Literal></td>
                            </tr>
                        </tfoot>
                    </table>
                </div>
                <asp:Label ID="lblEmpty" runat="server" CssClass="d-block text-muted text-center py-4" Visible="false"
                    Text="Không có đơn hàng nào được tính doanh thu trong khoảng thời gian này."></asp:Label>

                <asp:Panel ID="pnlPager" runat="server" CssClass="d-flex justify-content-center align-items-center gap-3 py-3">
                    <asp:LinkButton ID="btnPrev" runat="server" CssClass="btn btn-sm btn-outline-secondary"
                        OnClick="btnPrev_Click"><i class="bi bi-chevron-left"></i> Trước</asp:LinkButton>
                    <span class="small text-muted"><asp:Literal ID="litPageInfo" runat="server"></asp:Literal></span>
                    <asp:LinkButton ID="btnNext" runat="server" CssClass="btn btn-sm btn-outline-secondary"
                        OnClick="btnNext_Click">Sau <i class="bi bi-chevron-right"></i></asp:LinkButton>
                </asp:Panel>
            </div>
        </div>

    </asp:Panel>

    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.3/dist/chart.umd.min.js"></script>
    <script>
        (function () {
            // ----- Biểu đồ -----
            var canvas = document.getElementById('revenueChart');
            if (canvas && window.Chart) {
                new Chart(canvas, {
                    type: 'bar',
                    data: {
                        labels: <%= ChartLabels %>,
                        datasets: [{
                            label: 'Tổng doanh thu (gồm chưa thanh toán)',
                            data: <%= ChartAllValues %>,
                            backgroundColor: 'rgba(13, 110, 253, 0.35)',
                            borderRadius: 6
                        }, {
                            label: 'Doanh thu đã thanh toán',
                            data: <%= ChartValues %>,
                            backgroundColor: 'rgba(25, 135, 84, 0.80)',
                            borderRadius: 6
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: { display: true },
                            tooltip: { callbacks: { label: function (c) { return ' ' + c.dataset.label + ': ' + c.parsed.y.toLocaleString('vi-VN') + ' ₫'; } } }
                        },
                        scales: {
                            y: {
                                beginAtZero: true,
                                ticks: { callback: function (v) { return v.toLocaleString('vi-VN'); } }
                            }
                        }
                    }
                });
            }

            // ----- Nút chọn nhanh khoảng thời gian -----
            var fromEl = document.getElementById('<%= txtFrom.ClientID %>');
            var toEl = document.getElementById('<%= txtTo.ClientID %>');
            var groupEl = document.getElementById('<%= ddlGroup.ClientID %>');
            var viewBtn = document.getElementById('<%= btnView.ClientID %>');

            function two(n) { return (n < 10 ? '0' : '') + n; }
            function fmt(d) { return d.getFullYear() + '-' + two(d.getMonth() + 1) + '-' + two(d.getDate()); }
            function apply(from, to, group) {
                fromEl.value = fmt(from);
                toEl.value = fmt(to);
                groupEl.value = group;
                viewBtn.click();
            }

            var now = new Date();
            var y = now.getFullYear(), m = now.getMonth(), d = now.getDate();
            var today = new Date(y, m, d);

            var presets = {
                today: function () { apply(today, today, 'day'); },
                d7: function () { apply(new Date(y, m, d - 6), today, 'day'); },
                d30: function () { apply(new Date(y, m, d - 29), today, 'day'); },
                thisMonth: function () { apply(new Date(y, m, 1), today, 'day'); },
                lastMonth: function () { apply(new Date(y, m - 1, 1), new Date(y, m, 0), 'day'); },
                thisYear: function () { apply(new Date(y, 0, 1), today, 'month'); }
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
