<%@ Page Title="Sản phẩm - PerfumeShop" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="PerfumeShop.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container py-4">

        <nav aria-label="breadcrumb">
            <ol class="breadcrumb small">
                <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a></li>
                <li class="breadcrumb-item active" aria-current="page">Sản phẩm</li>
            </ol>
        </nav>

        <div class="row g-4">

            <!-- ===== BỘ LỌC ===== -->
            <aside class="col-12 col-lg-3">
                <button class="btn btn-outline-dark w-100 d-lg-none mb-3" type="button" data-bs-toggle="collapse" data-bs-target="#filterBox">
                    <i class="bi bi-funnel me-1"></i>Bộ lọc
                </button>
                <div class="collapse d-lg-block" id="filterBox">
                    <asp:Literal ID="litFilters" runat="server"></asp:Literal>
                </div>
            </aside>

            <!-- ===== DANH SÁCH ===== -->
            <section class="col-12 col-lg-9">

                <div class="d-flex flex-wrap justify-content-between align-items-end gap-2 mb-3">
                    <div>
                        <h1 class="h4 mb-1"><asp:Literal ID="litTitle" runat="server"></asp:Literal></h1>
                        <div class="text-muted small"><asp:Literal ID="litCount" runat="server"></asp:Literal></div>
                    </div>
                    <div class="sort-links">
                        <asp:Literal ID="litSort" runat="server"></asp:Literal>
                    </div>
                </div>

                <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty-box">
                    <i class="bi bi-search"></i>
                    <p class="mb-2">Không tìm thấy sản phẩm phù hợp.</p>
                    <a class="btn btn-dark btn-sm" href="<%= ResolveUrl("~/Products.aspx") %>">Xem tất cả sản phẩm</a>
                </asp:Panel>

                <div class="row g-3 row-cols-2 row-cols-md-3">
                    <asp:Repeater ID="rptProducts" runat="server">
                        <ItemTemplate>
                            <div class="col">
                                <div class="p-card">
                                    <div class="p-img"><%# Eval("ImgHtml") %></div>
                                    <div class="p-body">
                                        <div class="p-brand"><%#: Eval("Brand") %></div>
                                        <div class="p-name"><%#: Eval("Name") %></div>
                                        <div class="p-meta"><%#: Eval("Gender") %><%# Eval("Volumes") %></div>
                                        <div class="p-price"><%#: Eval("PriceText") %></div>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <asp:Literal ID="litPager" runat="server"></asp:Literal>

            </section>
        </div>
    </div>

</asp:Content>
