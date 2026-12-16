using System.Text.RegularExpressions;

namespace PerfumeShop.Helpers
{
    /// <summary>
    /// Quy tắc số điện thoại dùng chung cho Đăng ký, Trang cá nhân, Thanh toán và tìm kiếm trong Admin.
    /// Số hợp lệ: số di động Việt Nam 10 chữ số, đầu số 03, 05, 07, 08, 09 (ví dụ 0912345678).
    /// Số được lưu ở dạng đã chuẩn hóa (bắt đầu bằng 0, không có khoảng trắng/dấu).
    /// </summary>
    public static class PhoneHelper
    {
        public const string ErrorText =
            "Số điện thoại không hợp lệ. Vui lòng nhập số di động Việt Nam 10 chữ số (ví dụ: 0912345678 hoặc +84912345678).";

        private static readonly Regex JunkRx = new Regex(@"[\s.\-()]", RegexOptions.Compiled);
        private static readonly Regex ValidRx = new Regex(@"^0[35789][0-9]{8}$", RegexOptions.Compiled);
        private static readonly Regex SearchRx = new Regex(@"^[0-9+\s.\-()]+$", RegexOptions.Compiled);

        /// <summary>Bỏ khoảng trắng, dấu chấm, gạch, ngoặc; đổi +84 hoặc 84 ở đầu thành 0.</summary>
        public static string Normalize(string input)
        {
            string s = JunkRx.Replace(input ?? "", "");

            if (s.StartsWith("+84"))
            {
                string rest = s.Substring(3);
                s = rest.StartsWith("0") ? rest : "0" + rest;   // +84 0912... cũng được
            }
            else if (s.StartsWith("84") && s.Length == 11)
            {
                s = "0" + s.Substring(2);
            }
            return s;
        }

        /// <summary>Kiểm tra số ĐÃ chuẩn hóa (gọi Normalize trước).</summary>
        public static bool IsValid(string normalized)
        {
            return normalized != null && ValidRx.IsMatch(normalized);
        }

        /// <summary>
        /// Chuẩn hóa từ khóa tìm kiếm nếu nó trông giống số điện thoại; ngược lại trả về chính từ khóa.
        /// Gọi NGOÀI truy vấn LINQ (EF không dịch được hàm tự viết sang SQL).
        /// </summary>
        public static string SearchKey(string keyword)
        {
            keyword = (keyword ?? "").Trim();
            if (keyword == "" || !SearchRx.IsMatch(keyword)) return keyword;
            string n = Normalize(keyword);
            return n == "" ? keyword : n;
        }
    }
}
