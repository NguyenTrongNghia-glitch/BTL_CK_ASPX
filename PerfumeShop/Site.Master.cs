using System;
using System.Linq;
using System.Text;
using System.Web;
using PerfumeShop.Helpers;

namespace PerfumeShop
{
    /// <summary>Master Page dùng chung cho các trang bán hàng (header, menu, footer).</summary>
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        /// <summary>Admin không mua hàng nên không hiện giỏ hàng.</summary>
        protected bool IsAdminUser
        {
            get { return AuthHelper.IsAdmin(Session); }
        }

        protected int CartCount
        {
            get { return ShopHelper.CartCount(Session); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BuildAccount();

            if (!IsPostBack)
            {
                BindMenus();
            }
        }

        /// <summary>Nạp danh sách Nhóm hương, Nồng độ, Thương hiệu vào menu từ CSDL.</summary>
        private void BindMenus()
        {
            using (var db = new PerfumeShopDBEntities())
            {
                rptScents.DataSource = db.ScentGroups
                    .OrderBy(s => s.Name)
                    .Select(s => new { Id = s.ScentGroupId, s.Name })
                    .ToList();
                rptScents.DataBind();

                rptConcs.DataSource = db.Concentrations
                    .OrderBy(c => c.Name)
                    .Select(c => new { Id = c.ConcentrationId, c.Name })
                    .ToList();
                rptConcs.DataBind();

                rptBrands.DataSource = db.Brands
                    .Where(b => b.IsActive)
                    .OrderBy(b => b.BrandName)
                    .Select(b => new { Id = b.BrandId, Name = b.BrandName })
                    .ToList();
                rptBrands.DataBind();
            }
        }

        /// <summary>Khách: hiện Đăng nhập / Đăng ký. Đã đăng nhập: hiện tên + menu tài khoản.</summary>
        private void BuildAccount()
        {
            var sb = new StringBuilder();

            if (AuthHelper.IsLoggedIn(Session))
            {
                string name = HttpUtility.HtmlEncode(Convert.ToString(Session["FullName"]));

                sb.Append("<div class='dropdown'>");
                sb.Append("<a class='icon-link account-link dropdown-toggle' href='#' role='button' data-bs-toggle='dropdown'>");
                sb.Append("<i class='bi bi-person-circle'></i><span class='account-name'>" + name + "</span></a>");
                sb.Append("<ul class='dropdown-menu dropdown-menu-end'>");

                if (AuthHelper.IsAdmin(Session))
                {
                    sb.Append("<li><a class='dropdown-item' href='" + ResolveUrl("~/Admin/Default.aspx") + "'><i class='bi bi-speedometer2 me-2'></i>Trang quản trị</a></li>");
                }
                sb.Append("<li><a class='dropdown-item' href='" + ResolveUrl("~/MyAccount.aspx") + "'><i class='bi bi-person-lines-fill me-2'></i>Trang cá nhân</a></li>");
                sb.Append("<li><a class='dropdown-item' href='" + ResolveUrl("~/Logout.aspx") + "'><i class='bi bi-box-arrow-right me-2'></i>Đăng xuất</a></li>");
                sb.Append("</ul></div>");
            }
            else
            {
                sb.Append("<a class='icon-link account-link' href='" + ResolveUrl("~/Login.aspx") + "'>");
                sb.Append("<i class='bi bi-person'></i><span class='account-name'>Đăng nhập</span></a>");
                sb.Append("<a class='btn btn-sm btn-register ms-1' href='" + ResolveUrl("~/Register.aspx") + "'>Đăng ký</a>");
            }

            litAccount.Text = sb.ToString();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string kw = txtSearch.Text.Trim();
            string url = "~/Products.aspx" + (kw == "" ? "" : "?q=" + HttpUtility.UrlEncode(kw));
            Response.Redirect(url);
        }
    }
}