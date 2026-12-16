<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="PerfumeShop.Register" %>

<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Đăng ký - PerfumeShop</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Cormorant+Garamond:wght@500;600&display=swap" rel="stylesheet" />
    <link href="Content/auth.css" rel="stylesheet" />
</head>
<body class="auth-body">
    <form id="form1" runat="server" defaultbutton="btnRegister">
        <div class="auth-card">

            <div class="auth-brand">
                <p class="logo">PERFUMESHOP</p>
                <div>
                    <p class="tagline">Tìm mùi hương<br />thuộc về bạn.</p>
                    <p class="sub">Tạo tài khoản để đặt hàng nhanh hơn, lưu sản phẩm yêu thích và xem lại lịch sử mua sắm.</p>
                </div>
            </div>

            <div class="auth-form">
                <h1>Tạo tài khoản</h1>
                <p class="lead-sm">Chỉ mất một phút để đăng ký.</p>

                <asp:Literal ID="litMsg" runat="server"></asp:Literal>

                <div class="row g-3">
                    <div class="col-12">
                        <label for="txtFullName" class="form-label">Họ và tên</label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" MaxLength="100"
                            autocomplete="name" required="required" autofocus="autofocus"></asp:TextBox>
                    </div>

                    <div class="col-12 col-md-6">
                        <label for="txtUsername" class="form-label">Tên đăng nhập</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" MaxLength="50"
                            autocomplete="username" required="required"
                            pattern="[A-Za-z0-9_.]{3,50}" ToolTip="3-50 ký tự: chữ không dấu, số, dấu gạch dưới hoặc dấu chấm"></asp:TextBox>
                    </div>

                    <div class="col-12 col-md-6">
                        <label for="txtPhone" class="form-label">Số điện thoại</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="20"
                            autocomplete="tel" TextMode="Phone" required="required" placeholder="0912345678"
                            ToolTip="Số di động Việt Nam 10 chữ số, ví dụ 0912345678 hoặc +84912345678"></asp:TextBox>
                    </div>

                    <div class="col-12">
                        <label for="txtEmail" class="form-label">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="100"
                            autocomplete="email" required="required" TextMode="Email"></asp:TextBox>
                    </div>

                    <div class="col-12 col-md-6">
                        <label for="txtPassword" class="form-label">Mật khẩu</label>
                        <div class="pw-wrap">
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"
                                MaxLength="100" autocomplete="new-password" required="required" minlength="6"></asp:TextBox>
                            <button type="button" class="pw-toggle" tabindex="-1" aria-label="Hiện/ẩn mật khẩu" onclick="togglePw('txtPassword', this)">
                                <i class="bi bi-eye"></i>
                            </button>
                        </div>
                        <div class="form-text">Tối thiểu 6 ký tự.</div>
                    </div>

                    <div class="col-12 col-md-6">
                        <label for="txtConfirm" class="form-label">Nhập lại mật khẩu</label>
                        <div class="pw-wrap">
                            <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" CssClass="form-control"
                                MaxLength="100" autocomplete="new-password" required="required"></asp:TextBox>
                            <button type="button" class="pw-toggle" tabindex="-1" aria-label="Hiện/ẩn mật khẩu" onclick="togglePw('txtConfirm', this)">
                                <i class="bi bi-eye"></i>
                            </button>
                        </div>
                    </div>
                </div>

                <asp:Button ID="btnRegister" runat="server" Text="Đăng ký" CssClass="btn btn-gold w-100 mt-4" OnClick="btnRegister_Click" />

                <p class="text-center mt-4 mb-0">
                    Đã có tài khoản? <a href="Login.aspx">Đăng nhập</a>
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
