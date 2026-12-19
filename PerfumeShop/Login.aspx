<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="PerfumeShop.Login" %>

<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Đăng nhập - PerfumeShop</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Cormorant+Garamond:wght@500;600&display=swap" rel="stylesheet" />
    <link href="Content/auth.css" rel="stylesheet" />
</head>
<body class="auth-body">
    <form id="form1" runat="server" defaultbutton="btnLogin">
        <div class="auth-card">

            <div class="auth-brand">
                <p class="logo">PERFUMESHOP</p>
                <div>
                    <p class="tagline">Mỗi mùi hương<br />là một câu chuyện riêng.</p>
                    <p class="sub">Đăng nhập để mua sắm, lưu sản phẩm yêu thích và theo dõi đơn hàng của bạn.</p>
                </div>
            </div>

            <div class="auth-form">
                <h1>Đăng nhập</h1>
                <p class="lead-sm">Chào mừng bạn quay lại.</p>

                <asp:Literal ID="litMsg" runat="server"></asp:Literal>

                <div class="mb-3">
                    <label for="txtUsername" class="form-label">Tên đăng nhập</label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" MaxLength="50"
                        autocomplete="username" required="required" autofocus="autofocus"></asp:TextBox>
                </div>

                <div class="mb-4">
                    <label for="txtPassword" class="form-label">Mật khẩu</label>
                    <div class="pw-wrap">
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"
                            MaxLength="100" autocomplete="current-password" required="required"></asp:TextBox>
                        <button type="button" class="pw-toggle" tabindex="-1" aria-label="Hiện/ẩn mật khẩu" onclick="togglePw('txtPassword', this)">
                            <i class="bi bi-eye"></i>
                        </button>
                    </div>
                </div>

                <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="btn btn-gold w-100" OnClick="btnLogin_Click" />

                <a class="btn btn-skip w-100 mt-2" href="<%= SkipUrl %>">
                    <i class="bi bi-arrow-right-circle me-1"></i>Bỏ qua, tiếp tục xem sản phẩm
                </a>

                <p class="text-center mt-4 mb-0">
                    Chưa có tài khoản? <a href="<%= RegisterUrl %>">Đăng ký ngay</a>
                </p>
            </div>

        </div>
    </form>

    <script>
        function togglePw(id, btn) {
            var input = document.getElementById(id);
            var show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            btn.firstElementChild.className = show ? 'bi bi-eye-slash' : 'bi bi-eye';
        }
    </script>
</body>
</html>
