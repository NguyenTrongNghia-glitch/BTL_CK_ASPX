<%@ Page Title="Nồng độ - PerfumeShop Admin" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Concentrations.aspx.cs" Inherits="PerfumeShop.Admin.Concentrations" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-4">Quản lý nồng độ</h4>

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
                            <label class="form-label">Tên nồng độ <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" placeholder="vd: EDP, EDT, Parfum, Cologne..."></asp:TextBox>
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
                    <asp:GridView ID="gvConcs" runat="server" AutoGenerateColumns="false" DataKeyNames="ConcentrationId"
                        CssClass="table table-hover align-middle mb-0" GridLines="None"
                        OnRowCommand="gvConcs_RowCommand"
                        EmptyDataText="Chưa có nồng độ nào.">
                        <HeaderStyle CssClass="table-light" />
                        <EmptyDataRowStyle CssClass="text-center text-muted" />
                        <Columns>
                            <asp:TemplateField HeaderText="#">
                                <ItemTemplate><%# Eval("ConcentrationId") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tên nồng độ">
                                <ItemTemplate><span class="fw-semibold"><%#: Eval("Name") %></span></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Số sản phẩm">
                                <ItemTemplate><%# Eval("ProductCount") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="EditConc" CommandArgument='<%# Eval("ConcentrationId") %>'
                                        CssClass="btn btn-sm btn-outline-primary" ToolTip="Sửa"><i class="bi bi-pencil"></i></asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="DeleteConc" CommandArgument='<%# Eval("ConcentrationId") %>'
                                        CssClass="btn btn-sm btn-outline-danger" ToolTip="Xóa"
                                        OnClientClick="return confirm('Xóa nồng độ này?');"><i class="bi bi-trash"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

    </div>

</asp:Content>
