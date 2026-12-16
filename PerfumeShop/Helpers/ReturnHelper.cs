using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PerfumeShop.Helpers
{
    /// <summary>
    /// Giữ bộ lọc của danh sách sản phẩm (Products.aspx) đi theo khách qua trang chi tiết, thanh toán và đặt hàng,
    /// để bấm quay lại vẫn về đúng danh sách đã chọn. Tham số có tên "ret" và chỉ chứa các bộ lọc đã được kiểm tra,
    /// được dựng lại từ đầu nên không thể dùng để chuyển hướng ra ngoài website.
    /// </summary>
    public static class ReturnHelper
    {
        public const string Key = "ret";
        private static readonly string[] Genders = { "Nam", "Nữ", "Unisex" };

        /// <summary>Các bộ lọc giống hệt Products.aspx.</summary>
        public sealed class Filters
        {
            public string Gender = "";
            public int Brand, Scent, Conc;
            public string Q = "";
            public string Sort = "new";
            public int Page = 1;
        }

        /// <summary>Đọc chuỗi bộ lọc, ví dụ "gender=Nam&amp;scent=2", và chỉ giữ lại giá trị hợp lệ.</summary>
        public static Filters Parse(string raw)
        {
            var qs = HttpUtility.ParseQueryString(raw ?? "");
            var f = new Filters();

            string g = (qs["gender"] ?? "").Trim();
            f.Gender = Genders.FirstOrDefault(x => string.Equals(x, g, StringComparison.OrdinalIgnoreCase)) ?? "";
            f.Brand = ToInt(qs["brand"]);
            f.Scent = ToInt(qs["scent"]);
            f.Conc = ToInt(qs["conc"]);

            string q = (qs["q"] ?? "").Trim();
            f.Q = q.Length > 100 ? q.Substring(0, 100) : q;

            string s = (qs["sort"] ?? "").Trim().ToLowerInvariant();
            f.Sort = (s == "asc" || s == "desc") ? s : "new";

            f.Page = Math.Max(1, ToInt(qs["page"]));
            return f;
        }

        /// <summary>Chuỗi bộ lọc đã chuẩn hóa, không có dấu ?. Rỗng nếu không có bộ lọc nào.</summary>
        public static string Build(Filters f)
        {
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(f.Gender)) parts.Add("gender=" + HttpUtility.UrlEncode(f.Gender));
            if (f.Brand > 0) parts.Add("brand=" + f.Brand);
            if (f.Scent > 0) parts.Add("scent=" + f.Scent);
            if (f.Conc > 0) parts.Add("conc=" + f.Conc);
            if (!string.IsNullOrEmpty(f.Q)) parts.Add("q=" + HttpUtility.UrlEncode(f.Q));
            if (f.Sort != "new") parts.Add("sort=" + f.Sort);
            if (f.Page > 1) parts.Add("page=" + f.Page);
            return string.Join("&", parts);
        }

        /// <summary>Địa chỉ Products.aspx với các bộ lọc đã cho (chưa mã hóa HTML; dùng HtmlAttributeEncode khi ghi ra trang).</summary>
        public static string ProductsUrl(Filters f)
        {
            string qs = Build(f);
            return VirtualPathUtility.ToAbsolute("~/Products.aspx") + (qs == "" ? "" : "?" + qs);
        }

        /// <summary>Địa chỉ chi tiết sản phẩm, kèm chuỗi bộ lọc (retQuery) nếu có.</summary>
        public static string DetailUrl(int productId, string retQuery)
        {
            string url = VirtualPathUtility.ToAbsolute("~/ProductDetail.aspx") + "?id=" + productId;
            if (!string.IsNullOrEmpty(retQuery)) url += "&" + Key + "=" + HttpUtility.UrlEncode(retQuery);
            return url;
        }

        private static int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) && n > 0 ? n : 0;
        }
    }
}
