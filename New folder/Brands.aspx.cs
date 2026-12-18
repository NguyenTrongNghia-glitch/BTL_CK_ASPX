using System;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;

namespace PerfumeShop.Admin
{
    public partial class Brands : System.Web.UI.Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // Cần để FileUpload hoạt động
            if (Page.Form != null) Page.Form.Enctype = "multipart/form-data";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            litMsg.Text = "";   // xóa thông báo cũ mỗi lần postback

            if (!IsPostBack)
            {
                ResetForm();
                BindGrid();
            }
        }

        private void BindGrid()
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var data = db.Brands
                    .OrderBy(b => b.BrandName)
                    .Select(b => new
                    {
                        b.BrandId,
                        b.BrandName,
                        b.Country,
                        b.LogoUrl,
                        b.IsActive,
                        ProductCount = b.Products.Count()
                    })
                    .ToList();

                // Xóa dòng cuối của trang cuối thì lùi về trang trước, tránh hiện trang trống
                int maxPage = Math.Max(0, (data.Count - 1) / gvBrands.PageSize);
                if (gvBrands.PageIndex > maxPage) gvBrands.PageIndex = maxPage;

                gvBrands.DataSource = data;
                gvBrands.DataBind();
            }
        }

        private void ResetForm()
        {
            hfId.Value = "0";
            litFormTitle.Text = "Thêm thương hiệu";
            btnSave.Text = "Thêm mới";
            txtName.Text = "";
            txtCountry.Text = "";
            txtLogoUrl.Text = "";
            chkActive.Checked = true;
            imgLogo.Visible = false;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (name == "") { Msg(false, "Vui lòng nhập tên thương hiệu."); return; }

            string logo = txtLogoUrl.Text.Trim();
            if (fuLogo.HasFile)
            {
                string error;
                string saved = SaveLogo(out error);
                if (saved == null) { Msg(false, error); return; }
                logo = saved;
            }

            int id = ToInt(hfId.Value);

            using (var db = new PerfumeShopDBEntities())
            {
                if (db.Brands.Any(b => b.BrandName == name && b.BrandId != id))
                {
                    Msg(false, "Thương hiệu \"" + name + "\" đã tồn tại.");
                    return;
                }

                Brand brand;
                if (id == 0)
                {
                    brand = new Brand();
                    db.Brands.Add(brand);
                }
                else
                {
                    brand = db.Brands.Find(id);
                    if (brand == null) { Msg(false, "Không tìm thấy thương hiệu."); ResetForm(); BindGrid(); return; }
                }

                brand.BrandName = name;
                brand.Country = txtCountry.Text.Trim();
                brand.LogoUrl = logo;
                brand.IsActive = chkActive.Checked;

                db.SaveChanges();
            }

            Msg(true, id == 0 ? "Đã thêm thương hiệu." : "Đã cập nhật thương hiệu.");
            ResetForm();
            BindGrid();
        }

        protected void gvBrands_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBrands.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void gvBrands_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            if (e.CommandName == "EditBrand")
            {
                using (var db = new PerfumeShopDBEntities())
                {
                    var b = db.Brands.Find(id);
                    if (b == null) return;

                    hfId.Value = id.ToString();
                    litFormTitle.Text = "Sửa thương hiệu #" + id;
                    btnSave.Text = "Lưu thay đổi";
                    txtName.Text = b.BrandName;
                    txtCountry.Text = b.Country;
                    txtLogoUrl.Text = b.LogoUrl;
                    chkActive.Checked = (b.IsActive == true);

                    if (string.IsNullOrWhiteSpace(b.LogoUrl))
                    {
                        imgLogo.Visible = false;
                    }
                    else
                    {
                        imgLogo.ImageUrl = b.LogoUrl;
                        imgLogo.Visible = true;
                    }
                }
            }
            else if (e.CommandName == "DeleteBrand")
            {
                using (var db = new PerfumeShopDBEntities())
                {
                    var b = db.Brands.Find(id);
                    if (b == null) return;

                    int n = db.Products.Count(p => p.BrandId == id);
                    if (n > 0)
                    {
                        Msg(false, "Thương hiệu \"" + b.BrandName + "\" đang có " + n + " sản phẩm nên không thể xóa. Hãy bấm Sửa và bỏ chọn \"Đang hoạt động\" để ẩn đi.");
                        return;
                    }

                    db.Brands.Remove(b);
                    db.SaveChanges();
                }

                if (ToInt(hfId.Value) == id) ResetForm();
                Msg(true, "Đã xóa thương hiệu.");
                BindGrid();
            }
        }

        private string SaveLogo(out string error)
        {
            error = null;
            string ext = Path.GetExtension(fuLogo.FileName).ToLowerInvariant();
            string[] allowed = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

            if (Array.IndexOf(allowed, ext) < 0)
            {
                error = "Chỉ chấp nhận ảnh JPG, PNG, WEBP hoặc GIF.";
                return null;
            }
            if (fuLogo.PostedFile.ContentLength > 2 * 1024 * 1024)
            {
                error = "Ảnh quá lớn (tối đa 2MB).";
                return null;
            }

            string folder = Server.MapPath("~/Content/images/brands");
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString("N") + ext;
            fuLogo.SaveAs(Path.Combine(folder, fileName));
            return "~/Content/images/brands/" + fileName;
        }

        // ---------- tiện ích ----------
        private void Msg(bool ok, string text)
        {
            litMsg.Text = "<div class='alert alert-" + (ok ? "success" : "danger") + " alert-dismissible fade show' role='alert'>"
                        + Server.HtmlEncode(text)
                        + "<button type='button' class='btn-close' data-bs-dismiss='alert'></button></div>";
        }

        private static int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }

        protected string Img(object url)
        {
            string u = Convert.ToString(url);
            if (string.IsNullOrWhiteSpace(u))
                return "data:image/svg+xml;charset=utf-8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='44' height='44'%3E%3Crect width='44' height='44' fill='%23e9ecef'/%3E%3C/svg%3E";
            return u.StartsWith("~") ? ResolveUrl(u) : u;
        }
    }
}
