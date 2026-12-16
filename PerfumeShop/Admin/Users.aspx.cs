using System;
using System.Linq;
using System.Web.UI.WebControls;
using PerfumeShop.Helpers;

namespace PerfumeShop.Admin
{
    public partial class Users : System.Web.UI.Page
    {
        // Giá trị lưu trong cột User.Role
        private const string ROLE_ADMIN = "Admin";
        private const string ROLE_USER = "User";

        protected void Page_Load(object sender, EventArgs e)
        {
            litMsg.Text = "";   // xóa thông báo cũ mỗi lần postback

            if (!IsPostBack)
            {
                BindAll();
            }
        }

        // =====================================================================
        //  DANH SÁCH
        // =====================================================================

        private void BindAll()
        {
            string role = hfRole.Value;
            string kw = txtSearch.Text.Trim();

            using (var db = new PerfumeShopDBEntities())
            {
                // Số lượng hiển thị trên các tab
                int total = db.Users.Count();
                int admins = db.Users.Count(u => u.Role == ROLE_ADMIN);
                int users = db.Users.Count(u => u.Role == ROLE_USER);

                lnkAll.Text = "Tất cả (" + total + ")";
                lnkAdmin.Text = "Quản trị viên (" + admins + ")";
                lnkUser.Text = "Khách hàng (" + users + ")";

                lnkAll.CssClass = "nav-link" + (role == "" ? " active" : "");
                lnkAdmin.CssClass = "nav-link" + (role == ROLE_ADMIN ? " active" : "");
                lnkUser.CssClass = "nav-link" + (role == ROLE_USER ? " active" : "");

                // Danh sách
                var q = db.Users.AsQueryable();

                if (role != "") q = q.Where(u => u.Role == role);

                if (kw != "")
                {
                    // Từ khóa dạng số điện thoại (có dấu cách, +84...) được chuẩn hóa trước khi tìm
                    string kwPhone = PhoneHelper.SearchKey(kw);

                    q = q.Where(u => u.FullName.Contains(kw)
                                  || u.Username.Contains(kw)
                                  || u.Email.Contains(kw)
                                  || u.Phone.Contains(kw)
                                  || u.Phone.Contains(kwPhone));
                }

                var data = q
                    .OrderByDescending(u => u.CreatedAt)
                    .ThenByDescending(u => u.UserId)
                    .Select(u => new
                    {
                        u.UserId,
                        u.FullName,
                        u.Username,
                        u.Email,
                        u.Phone,
                        u.Role,
                        u.CreatedAt
                    })
                    .ToList();

                gvUsers.DataSource = data;
                gvUsers.DataBind();
            }
        }

        protected void Tab_Click(object sender, EventArgs e)
        {
            hfRole.Value = ((LinkButton)sender).CommandArgument;
            gvUsers.PageIndex = 0;
            BindAll();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvUsers.PageIndex = 0;
            BindAll();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            hfRole.Value = "";
            gvUsers.PageIndex = 0;
            BindAll();
        }

        protected void gvUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUsers.PageIndex = e.NewPageIndex;
            BindAll();
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteUser") return;

            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            using (var db = new PerfumeShopDBEntities())
            {
                var u = db.Users.Find(id);
                if (u == null) { Msg(false, "Không tìm thấy người dùng."); BindAll(); return; }

                if (string.Equals((u.Role ?? "").Trim(), ROLE_ADMIN, StringComparison.OrdinalIgnoreCase))
                {
                    Msg(false, "Không thể xóa tài khoản quản trị viên.");
                    return;
                }

                int orders = db.Orders.Count(o => o.UserId == id);
                if (orders > 0)
                {
                    Msg(false, "Khách hàng \"" + u.FullName + "\" đã có " + orders + " đơn hàng nên không thể xóa (để giữ lịch sử đơn hàng).");
                    return;
                }

                // Xóa danh sách yêu thích của khách trước
                db.Favorites.RemoveRange(db.Favorites.Where(f => f.UserId == id));
                db.Users.Remove(u);
                db.SaveChanges();

                Msg(true, "Đã xóa khách hàng.");
            }

            BindAll();
        }

        // =====================================================================
        //  TIỆN ÍCH
        // =====================================================================

        private void Msg(bool ok, string text)
        {
            litMsg.Text = "<div class='alert alert-" + (ok ? "success" : "danger") + " alert-dismissible fade show' role='alert'>"
                        + Server.HtmlEncode(text)
                        + "<button type='button' class='btn-close' data-bs-dismiss='alert'></button></div>";
        }

        protected bool IsAdmin(object role)
        {
            return string.Equals((Convert.ToString(role) ?? "").Trim(), ROLE_ADMIN, StringComparison.OrdinalIgnoreCase);
        }

        protected string Dt(object value)
        {
            if (value == null || value == DBNull.Value) return "—";
            return Convert.ToDateTime(value).ToString("dd/MM/yyyy HH:mm");
        }

        /// <summary>Chữ cái đầu của tên để vẽ avatar tròn.</summary>
        protected string Initial(object fullName)
        {
            string s = (Convert.ToString(fullName) ?? "").Trim();
            return s == "" ? "?" : s.Substring(s.LastIndexOf(' ') + 1, 1).ToUpper();
        }
    }
}
