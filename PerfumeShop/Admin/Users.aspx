<%@ Page Title="Người dùng - PerfumeShop Admin" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="PerfumeShop.Admin.Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .gv-pager table { margin: .75rem auto; }
        .gv-pager td a, .gv-pager td span {
            display: inline-block; padding: .3rem .65rem; margin: 0 2px;
            border: 1px solid #dee2e6; border-radius: .375rem;
            text-decoration: none; color: #0d6efd; background: #fff;
        }
        .gv-pager td span { background: #0d6efd; color: #fff; border-color: #0d6efd; }
        .avatar {
            width: 38px; height: 38px; border-radius: 50%;
            background: #e9ecef; color: #495057; font-weight: 600;
            display: inline-flex; align-items: center; justify-content: center;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-4">Quản lý người dùng</h4>

    <asp:Literal ID="litMsg" runat="server"></asp:Literal>
    <asp:HiddenField ID="hfRole" runat="server" Value="" />

    <!-- Tab lọc theo vai trò -->
    <ul class="nav nav-pills mb-3 gap-1">
        <li class="nav-item">
            <asp:LinkButton ID="lnkAll" runat="server" CssClass="nav-link" CommandArgument="" OnClick="Tab_Click"></asp:LinkButton>
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="lnkAdmin" runat="server" CssClass="nav-link" CommandArgument="Admin" OnClick="Tab_Click"></asp:LinkButton>
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="lnkUser" runat="server" CssClass="nav-link" CommandArgument="User" OnClick="Tab_Click"></asp:LinkButton>
        </li>
    </ul>

    <!-- Tìm kiếm -->
    <div class="card border-0 shadow-sm mb-3">
        <div class="card-body">
            <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnSearch">
                <div class="row g-2">
                    <div class="col-12 col-md-8">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Tìm theo tên, tên đăng nhập, email, số điện thoại..."></asp:TextBox>
                    </div>
                    <div class="col-12 col-md-4 d-flex gap-2">
                        <asp:Button ID="btnSearch" runat="server" Text="Tìm" CssClass="btn btn-dark flex-fill" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Đặt lại" CssClass="btn btn-outline-secondary flex-fill" OnClick="btnReset_Click" />
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>

    <!-- Bảng người dùng -->
    <div class="card border-0 shadow-sm">
        <div class="table-responsive">
            <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="false" DataKeyNames="UserId"
                CssClass="table table-hover align-middle mb-0" GridLines="None"
                AllowPaging="true" PageSize="10"
                OnPageIndexChanging="gvUsers_PageIndexChanging"
                OnRowCommand="gvUsers_RowCommand"
                EmptyDataText="Không có người dùng nào.">
                <HeaderStyle CssClass="table-light" />
                <PagerStyle CssClass="gv-pager" HorizontalAlign="Center" />
                <EmptyDataRowStyle CssClass="text-center text-muted" />
                <Columns>
                    <asp:TemplateField HeaderText="Tên khách hàng">
                        <ItemTemplate>
                            <div class="d-flex align-items-center gap-2">
                                <span class="avatar"><%#: Initial(Eval("FullName")) %></span>
                                <div>
                                    <div class="fw-semibold"><%#: Eval("FullName") %></div>
                                    <div class="small text-muted"><%#: Eval("Email") %></div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Tên đăng nhập">
                        <ItemTemplate><%#: Eval("Username") %></ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Điện thoại">
                        <ItemTemplate><%#: Eval("Phone") %></ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Vai trò">
                        <ItemTemplate>
                            <span class="badge <%# IsAdmin(Eval("Role")) ? "bg-dark" : "bg-info text-dark" %>">
                                <%# IsAdmin(Eval("Role")) ? "Quản trị viên" : "Khách hàng" %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Ngày đăng ký">
                        <ItemTemplate><%# Dt(Eval("CreatedAt")) %></ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="DeleteUser" CommandArgument='<%# Eval("UserId") %>'
                                CssClass="btn btn-sm btn-outline-danger" ToolTip="Xóa khách hàng"
                                Visible='<%# !IsAdmin(Eval("Role")) %>'
                                OnClientClick="return confirm('Xóa khách hàng này? Hành động không thể hoàn tác.');"><i class="bi bi-trash"></i> Xóa</asp:LinkButton>
                            <%# IsAdmin(Eval("Role")) ? "<span class='text-muted small'>—</span>" : "" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

</asp:Content>
