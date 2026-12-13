<%@ Page Title="Nhóm hương - PerfumeShop Admin" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ScentGroups.aspx.cs" Inherits="PerfumeShop.Admin.ScentGroups" %>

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

    <h4 class="mb-4">Quản lý nhóm hương</h4>

    <asp:Literal ID="litMsg" runat="server"></asp:Literal>
    <asp:HiddenField ID="hfId" runat="server" Value="0" />

    <div class="row g-3">

        <!-- FORM THÊM / SỬA -->
        <div class="col-12 col-lg-4">
            <div class="card border-0 shadow-sm">
                <div class="card-header bg-white border-0 pt-3">
                    <h6 class="mb-0"><asp:Literal ID="litFormTitle" runat="server"></asp:Literal></h6>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnSave">
                        <div class="mb-3">
                            <label class="form-label">Tên nhóm hương <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" placeholder="vd: Hương hoa cỏ, Gỗ, Cam chanh..."></asp:TextBox>
                        </div>
                        <div class="d-flex gap-2">
                            <asp:Button ID="btnSave" runat="server" Text="Thêm mới" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                            <asp:Button ID="btnCancel" runat="server" Text="Làm mới form" CssClass="btn btn-outline-secondary" OnClick="btnCancel_Click" />
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>

        <!-- DANH SÁCH -->
        <div class="col-12 col-lg-8">
            <div class="card border-0 shadow-sm">
                <div class="table-responsive">
                    <asp:GridView ID="gvScents" runat="server" AutoGenerateColumns="false" DataKeyNames="ScentGroupId"
                        CssClass="table table-hover align-middle mb-0" GridLines="None"
                        AllowPaging="true" PageSize="5"
                        OnPageIndexChanging="gvScents_PageIndexChanging"
                        OnRowCommand="gvScents_RowCommand"
                        EmptyDataText="Chưa có nhóm hương nào.">
                        <HeaderStyle CssClass="table-light" />
                        <PagerStyle CssClass="gv-pager" HorizontalAlign="Center" />
                        <EmptyDataRowStyle CssClass="text-center text-muted" />
                        <Columns>
                            <asp:TemplateField HeaderText="#">
                                <ItemTemplate><%# Eval("ScentGroupId") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tên nhóm hương">
                                <ItemTemplate><span class="fw-semibold"><%#: Eval("Name") %></span></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Số sản phẩm">
                                <ItemTemplate><%# Eval("ProductCount") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="EditScent" CommandArgument='<%# Eval("ScentGroupId") %>'
                                        CssClass="btn btn-sm btn-outline-primary" ToolTip="Sửa"><i class="bi bi-pencil"></i></asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="DeleteScent" CommandArgument='<%# Eval("ScentGroupId") %>'
                                        CssClass="btn btn-sm btn-outline-danger" ToolTip="Xóa"
                                        OnClientClick="return confirm('Xóa nhóm hương này?');"><i class="bi bi-trash"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

    </div>

</asp:Content>
