-- Tạo tài khoản quản trị đầu tiên cho PerfumeShop
-- Tên đăng nhập: admin      Mật khẩu: Admin@123   (HÃY ĐỔI SAU KHI ĐĂNG NHẬP LẦN ĐẦU, hoặc tạo lại hash khác)
-- PasswordHash theo định dạng của PasswordHelper:  base64(salt):base64(SHA256(salt + mật khẩu))
-- Chạy trong SQL Server Management Studio, kết nối .\SQLEXPRESS.

USE PerfumeShopDB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
BEGIN
    INSERT INTO dbo.Users (FullName, Phone, Email, Username, PasswordHash, Role, CreatedAt, IsActive)
    VALUES (N'Quản trị viên', NULL, N'admin@perfumeshop.local', 'admin',
            'zzvXf93aFfQhkAlAT4WmVA==:HQPaz1F0zspCi+H9UmEZNFV/9k+ywAoGYqKvkvnkH4M=',
            'Admin', SYSDATETIME(), 1);
END
ELSE
BEGIN
    -- Nếu tài khoản admin đã có sẵn (ví dụ do dữ liệu mẫu cũ có kiểu băm khác), đặt lại mật khẩu về Admin@123
    UPDATE dbo.Users
    SET PasswordHash = 'zzvXf93aFfQhkAlAT4WmVA==:HQPaz1F0zspCi+H9UmEZNFV/9k+ywAoGYqKvkvnkH4M=',
        Role = 'Admin',
        IsActive = 1
    WHERE Username = 'admin';
END
GO

SELECT UserId, Username, Role, IsActive FROM dbo.Users;
