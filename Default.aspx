<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PerfumeShop.Default" %>

<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Trang chủ - PerfumeShop</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <!-- TRANG TẠM: thay bằng trang chủ bán hàng của bạn. Giữ lại phần hiển thị đăng nhập/đăng xuất nếu muốn. -->
        <div class="container py-5" style="max-width: 640px;">
            <div class="card border-0 shadow-sm">
                <div class="card-body p-4 text-center">
                    <h1 class="h3 mb-3">PerfumeShop</h1>
                    <asp:Literal ID="litBody" runat="server"></asp:Literal>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
