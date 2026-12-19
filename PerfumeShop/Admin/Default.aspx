<%@ Page Title="Dashboard - PerfumeShop Admin" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PerfumeShop.Admin.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-4">Tổng quan</h4>

    <!-- ===== THẺ THỐNG KÊ ===== -->
    <div class="row g-3 mb-2">
        <div class="col-12 col-sm-6 col-xl">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-body d-flex align-items-center justify-content-between">
                    <div>
                        <div class="text-muted small">Tổng doanh thu <span class="text-nowrap">(gồm chưa thanh toán)</span></div>
                        <div class="fs-4 fw-bold"><asp:Literal ID="litRevenue" runat="server"></asp:Literal></div>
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
                        <div class="fs-4 fw-bold"><asp:Literal ID="litPaidRevenue" runat="server"></asp:Literal></div>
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
                        <div class="text-muted small">Tổng đơn hàng</div>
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
                        <div class="text-muted small">Sản phẩm đang bán</div>
                        <div class="fs-4 fw-bold"><asp:Literal ID="litProducts" runat="server"></asp:Literal></div>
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
                        <div class="text-muted small">Khách hàng</div>
                        <div class="fs-4 fw-bold"><asp:Literal ID="litUsers" runat="server"></asp:Literal></div>
                    </div>
                    <div class="rounded-circle bg-info bg-opacity-10 text-info d-flex align-items-center justify-content-center" style="width:52px;height:52px;">
                        <i class="bi bi-people fs-4"></i>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="text-muted small mb-4">
        <strong>Doanh thu đã thanh toán</strong> chỉ tính đơn Hoàn thành (admin đã xác nhận thanh toán), theo ngày xác nhận thanh toán. <strong>Tổng doanh thu</strong> = đã thanh toán + đơn chưa hoàn thành (chờ xác nhận, đang giao, đã giao thành công), theo ngày đặt hàng.
        Đơn yêu cầu hủy và đã hủy không được tính. Số liệu khớp với mục <a href="Revenue.aspx">Doanh thu</a>.
    </div>

    <!-- ===== BIỂU ĐỒ DOANH THU ===== -->
    <div class="card border-0 shadow-sm mb-4">
        <div class="card-header bg-white border-0 pt-3">
            <h6 class="mb-0">Doanh thu 6 tháng gần nhất</h6>
        </div>
        <div class="card-body">
            <div style="position:relative; width:100%; height:420px;">
                <canvas id="revenueChart"></canvas>
            </div>
        </div>
    </div>

    <!-- ===== BÁN CHẠY + TỒN KHO THẤP ===== -->
    <div class="row g-3">
        <div class="col-12 col-xl-6">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-header bg-white border-0 pt-3">
                    <h6 class="mb-0"><i class="bi bi-fire text-danger me-1"></i> Top 5 sản phẩm bán chạy</h6>
                </div>
                <div class="card-body p-0">
                    <div class="table-responsive">
                        <table class="table table-hover align-middle mb-0">
                            <thead class="table-light">
                                <tr>
                                    <th>Sản phẩm</th>
                                    <th>Thương hiệu</th>
                                    <th class="text-end">Đã bán</th>
                                    <th class="text-end">Doanh thu</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptBest" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td class="fw-semibold"><%# Eval("Name") %></td>
                                            <td><%# Eval("Brand") %></td>
                                            <td class="text-end"><%# Eval("Sold") %></td>
                                            <td class="text-end"><%# Vnd(Eval("Revenue")) %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                    <asp:Label ID="lblNoBest" runat="server" CssClass="d-block text-muted text-center py-4" Visible="false" Text="Chưa có dữ liệu bán hàng."></asp:Label>
                </div>
            </div>
        </div>

        <div class="col-12 col-xl-6">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-header bg-white border-0 pt-3">
                    <h6 class="mb-0"><i class="bi bi-exclamation-triangle text-warning me-1"></i> Tồn kho thấp (≤ 10)</h6>
                </div>
                <div class="card-body p-0">
                    <div class="table-responsive">
                        <table class="table table-hover align-middle mb-0">
                            <thead class="table-light">
                                <tr>
                                    <th>Sản phẩm</th>
                                    <th>Dung tích</th>
                                    <th class="text-end">Tồn kho</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptLow" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td class="fw-semibold"><%# Eval("Name") %></td>
                                            <td><%# Eval("VolumeMl") %> ml</td>
                                            <td class="text-end">
                                                <span class="badge <%# Convert.ToInt32(Eval("Stock")) == 0 ? "bg-danger" : "bg-warning text-dark" %>">
                                                    <%# Convert.ToInt32(Eval("Stock")) == 0 ? "Hết hàng" : Eval("Stock") %>
                                                </span>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                    <asp:Label ID="lblNoLow" runat="server" CssClass="d-block text-muted text-center py-4" Visible="false" Text="Tất cả sản phẩm đều đủ hàng."></asp:Label>
                </div>
            </div>
        </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.3/dist/chart.umd.min.js"></script>
    <script>
        new Chart(document.getElementById('revenueChart'), {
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
                    data: <%= ChartPaidValues %>,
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
    </script>

</asp:Content>
