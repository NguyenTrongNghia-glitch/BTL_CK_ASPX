using System;
using System.Web.SessionState;

namespace PerfumeShop.Helpers
{
    /// <summary>
    /// Quản lý trạng thái đăng nhập bằng Session.
    /// Các khóa Session: UserId, Username, FullName, Role ("Admin" hoặc "User").
    /// </summary>
    public static class AuthHelper
    {
        public const string RoleAdmin = "Admin";
        public const string RoleUser = "User";

        public const string AdminHome = "~/Admin/Default.aspx";
        public const string UserHome = "~/Default.aspx";

        /// <summary>Chuẩn hóa giá trị cột Role: "Admin" (không phân biệt hoa thường) -> Admin, còn lại -> User.</summary>
        public static string NormalizeRole(string role)
        {
            return string.Equals((role ?? "").Trim(), RoleAdmin, StringComparison.OrdinalIgnoreCase)
                ? RoleAdmin
                : RoleUser;
        }

        /// <summary>Ghi thông tin người dùng vào Session sau khi đăng nhập đúng.</summary>
        public static void SignIn(HttpSessionState session, PerfumeShop.User user)
        {
            session.Clear(); // bỏ mọi dữ liệu của phiên trước
            session["UserId"] = user.UserId;
            session["Username"] = user.Username;
            session["FullName"] = user.FullName;
            session["Role"] = NormalizeRole(user.Role);
        }

        public static void SignOut(HttpSessionState session)
        {
            session.Clear();
            session.Abandon();
        }

        public static bool IsLoggedIn(HttpSessionState session)
        {
            return session != null && session["UserId"] != null && session["Role"] != null;
        }

        public static bool IsAdmin(HttpSessionState session)
        {
            return IsLoggedIn(session)
                && string.Equals(Convert.ToString(session["Role"]), RoleAdmin, StringComparison.OrdinalIgnoreCase);
        }

        public static string CurrentRole(HttpSessionState session)
        {
            return IsLoggedIn(session) ? Convert.ToString(session["Role"]) : "";
        }

        /// <summary>Trang chủ tương ứng với vai trò: Admin -> trang quản trị, User -> trang bán hàng.</summary>
        public static string HomeUrl(string role)
        {
            return NormalizeRole(role) == RoleAdmin ? AdminHome : UserHome;
        }

        /// <summary>
        /// Chỉ cho phép quay lại một địa chỉ nội bộ của website (tránh Open Redirect).
        /// Người dùng thường không được quay lại khu vực /Admin; không quay lại trang Login/Register/Logout.
        /// </summary>
        public static bool IsSafeReturnUrl(string url, string role)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;

            bool local = url.StartsWith("/", StringComparison.Ordinal) || url.StartsWith("~/", StringComparison.Ordinal);
            if (!local) return false;

            if (url.StartsWith("//", StringComparison.Ordinal) || url.StartsWith("/\\", StringComparison.Ordinal)) return false;
            if (url.Contains("://") || url.Contains("\\")) return false;

            string lower = url.ToLowerInvariant();
            if (lower.Contains("/login") || lower.Contains("/logout") || lower.Contains("/register")) return false;
            if (NormalizeRole(role) != RoleAdmin && lower.Contains("/admin")) return false;

            return true;
        }
    }
}
