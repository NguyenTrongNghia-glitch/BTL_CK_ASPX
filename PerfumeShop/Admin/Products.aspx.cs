using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;

namespace PerfumeShop.Admin
{
    public partial class Products : System.Web.UI.Page
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        protected void Page_Init(object sender, EventArgs e)
        {
            // Cần để FileUpload hoạt động dù panel ban đầu đang ẩn
            if (Page.Form != null) Page.Form.Enctype = "multipart/form-data";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            litMsg.Text = "";   // xóa thông báo cũ ở mỗi lần postback

            if (!IsPostBack)
            {
                BindLookups();
                BindProducts();
            }
        }

        // =====================================================================
        //  DANH SÁCH
        // =====================================================================

        private void BindLookups()
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var brands = db.Brands.OrderBy(b => b.BrandName).ToList()
                    .Select(b => new KeyValuePair<string, string>(b.BrandName, b.BrandId.ToString())).ToList();
                var scents = db.ScentGroups.OrderBy(s => s.Name).ToList()
                    .Select(s => new KeyValuePair<string, string>(s.Name, s.ScentGroupId.ToString())).ToList();
                var concs = db.Concentrations.OrderBy(c => c.Name).ToList()
                    .Select(c => new KeyValuePair<string, string>(c.Name, c.ConcentrationId.ToString())).ToList();

                Fill(ddlBrandFilter, brands, "Tất cả thương hiệu");
                Fill(ddlScentFilter, scents, "Tất cả nhóm hương");
                Fill(ddlConcFilter, concs, "Tất cả nồng độ");

                Fill(ddlBrand, brands, "-- Chọn thương hiệu --");
                Fill(ddlScentGroup, scents, "-- Chọn nhóm hương --");
                Fill(ddlConcentration, concs, "-- Chọn nồng độ --");
            }
        }

        private static void Fill(DropDownList ddl, List<KeyValuePair<string, string>> items, string firstText)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem(firstText, "0"));
            foreach (var kv in items)
            {
                ddl.Items.Add(new ListItem(kv.Key, kv.Value));
            }
        }

        private void BindProducts()
        {
            string kw = txtSearch.Text.Trim();
            int brandId = ToInt(ddlBrandFilter.SelectedValue);
            int scentId = ToInt(ddlScentFilter.SelectedValue);
            int concId = ToInt(ddlConcFilter.SelectedValue);
            string status = ddlStatusFilter.SelectedValue;

            using (var db = new PerfumeShopDBEntities())
            {
                var q = db.Products.AsQueryable();

                if (kw != "") q = q.Where(p => p.Name.Contains(kw));
                if (brandId > 0) q = q.Where(p => p.BrandId == brandId);
                if (scentId > 0) q = q.Where(p => p.ScentGroupId == scentId);
                if (concId > 0) q = q.Where(p => p.ConcentrationId == concId);
                if (status == "1") q = q.Where(p => p.IsActive == true);
                else if (status == "0") q = q.Where(p => p.IsActive != true);

                var data = q.OrderByDescending(p => p.ProductId)
                    .Select(p => new
                    {
                        p.ProductId,
                        p.Name,
                        Brand = p.Brand.BrandName,
                        Concentration = p.Concentration.Name,
                        ScentGroup = p.ScentGroup.Name,
                        p.Gender,
                        p.ImageUrl,
                        p.IsActive,
                        MinPrice = p.ProductVariants.Min(v => (decimal?)v.Price),
                        Stock = p.ProductVariants.Sum(v => (int?)v.Stock) ?? 0,
                        VariantCount = p.ProductVariants.Count()
                    })
                    .ToList();

                gvProducts.DataSource = data;
                gvProducts.DataBind();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            gvProducts.PageIndex = 0;
            BindProducts();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlBrandFilter.SelectedIndex = 0;
            ddlScentFilter.SelectedIndex = 0;
            ddlConcFilter.SelectedIndex = 0;
            ddlStatusFilter.SelectedIndex = 0;
            gvProducts.PageIndex = 0;
            BindProducts();
        }

        protected void gvProducts_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvProducts.PageIndex = e.NewPageIndex;
            BindProducts();
        }

        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            switch (e.CommandName)
            {
                case "EditProduct":
                    ShowEdit(id);
                    break;

                case "ToggleProduct":
                    using (var db = new PerfumeShopDBEntities())
                    {
                        var p = db.Products.Find(id);
                        if (p != null)
                        {
                            p.IsActive = !(p.IsActive == true);
                            db.SaveChanges();
                            Msg(true, p.IsActive == true ? "Đã hiện sản phẩm." : "Đã ẩn sản phẩm.");
                        }
                    }
                    BindProducts();
                    break;

                case "DeleteProduct":
                    DeleteProduct(id);
                    BindProducts();
                    break;
            }
        }

        private void DeleteProduct(int id)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var p = db.Products.Find(id);
                if (p == null) return;

                bool inOrders = db.OrderDetails.Any(d => d.ProductVariant.ProductId == id);
                if (inOrders)
                {
                    Msg(false, "Sản phẩm này đã có trong đơn hàng nên không thể xóa. Hãy dùng nút Ẩn để ngừng bán.");
                    return;
                }

                db.Favorites.RemoveRange(db.Favorites.Where(f => f.ProductId == id));
                db.ProductVariants.RemoveRange(db.ProductVariants.Where(v => v.ProductId == id));
                db.Products.Remove(p);
                db.SaveChanges();
                Msg(true, "Đã xóa sản phẩm.");
            }
        }

        // =====================================================================
        //  THÊM / SỬA SẢN PHẨM
        // =====================================================================

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            ShowEdit(0);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ShowList();
        }

        private void ShowList()
        {
            pnlEdit.Visible = false;
            pnlList.Visible = true;
            BindProducts();
        }

        private void ShowEdit(int id)
        {
            hfProductId.Value = id.ToString();
            pnlList.Visible = false;
            pnlEdit.Visible = true;

            if (id == 0)
            {
                litEditTitle.Text = "Thêm sản phẩm mới";
                txtName.Text = "";
                txtDescription.Text = "";
                txtImageUrl.Text = "";
                ddlBrand.SelectedIndex = 0;
                ddlScentGroup.SelectedIndex = 0;
                ddlConcentration.SelectedIndex = 0;
                ddlGender.SelectedIndex = 0;
                chkActive.Checked = true;
                imgPreview.Visible = false;

                // Thêm mới: nhập dung tích / giá / tồn kho ngay trong khung thông tin sản phẩm
                txtFirstVolume.Text = "";
                txtFirstPrice.Text = "";
                txtFirstStock.Text = "";
                pnlFirstVariant.Visible = true;
                pnlVariantCard.Visible = false;
                pnlVariants.Visible = false;
                return;
            }

            using (var db = new PerfumeShopDBEntities())
            {
                var p = db.Products.Find(id);
                if (p == null)
                {
                    Msg(false, "Không tìm thấy sản phẩm.");
                    ShowList();
                    return;
                }

                litEditTitle.Text = "Sửa sản phẩm #" + p.ProductId;
                txtName.Text = p.Name;
                txtDescription.Text = p.Description;
                txtImageUrl.Text = p.ImageUrl;
                chkActive.Checked = (p.IsActive == true);

                Select(ddlBrand, p.BrandId);
                Select(ddlScentGroup, p.ScentGroupId);
                Select(ddlConcentration, p.ConcentrationId);

                string gender = p.Gender ?? "";
                if (gender != "" && ddlGender.Items.FindByValue(gender) == null)
                    ddlGender.Items.Add(new ListItem(gender, gender));   // giữ giá trị cũ nếu khác Nam/Nữ/Unisex
                Select(ddlGender, gender);

                ShowPreview(p.ImageUrl);
            }

            pnlFirstVariant.Visible = false;
            pnlVariantCard.Visible = true;
            pnlVariants.Visible = true;
            BindVariants(id);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            int brandId = ToInt(ddlBrand.SelectedValue);
            int scentId = ToInt(ddlScentGroup.SelectedValue);
            int concId = ToInt(ddlConcentration.SelectedValue);

            if (name == "") { Msg(false, "Vui lòng nhập tên sản phẩm."); return; }
            if (brandId == 0) { Msg(false, "Vui lòng chọn thương hiệu."); return; }
            if (scentId == 0) { Msg(false, "Vui lòng chọn nhóm hương."); return; }
            if (concId == 0) { Msg(false, "Vui lòng chọn nồng độ."); return; }

            int id = ToInt(hfProductId.Value);
            bool isNew = (id == 0);

            // Thêm mới: bắt buộc nhập dung tích, giá, tồn kho (tạo biến thể đầu tiên cùng lúc với sản phẩm)
            int firstVolume = 0, firstStock = 0;
            decimal firstPrice = 0;
            if (isNew)
            {
                if (!int.TryParse(txtFirstVolume.Text.Trim(), out firstVolume) || firstVolume <= 0)
                { Msg(false, "Vui lòng nhập dung tích (số nguyên dương, đơn vị ml)."); return; }
                if (!ParseMoney(txtFirstPrice.Text, out firstPrice) || firstPrice < 0)
                { Msg(false, "Vui lòng nhập giá hợp lệ (₫)."); return; }
                if (!int.TryParse(txtFirstStock.Text.Trim(), out firstStock) || firstStock < 0)
                { Msg(false, "Vui lòng nhập tồn kho (số nguyên không âm)."); return; }
            }

            string imageUrl = txtImageUrl.Text.Trim();
            if (fuImage.HasFile)
            {
                string error;
                string saved = SaveImage(out error);
                if (saved == null) { Msg(false, error); return; }
                imageUrl = saved;
            }

            using (var db = new PerfumeShopDBEntities())
            {
                Product p;
                if (isNew)
                {
                    p = new Product();
                    p.CreatedAt = DateTime.Now;

                    // Sản phẩm + biến thể đầu tiên được lưu trong cùng một lần SaveChanges
                    p.ProductVariants.Add(new ProductVariant { VolumeMl = firstVolume, Price = firstPrice, Stock = firstStock });
                    db.Products.Add(p);
                }
                else
                {
                    p = db.Products.Find(id);
                    if (p == null) { Msg(false, "Không tìm thấy sản phẩm."); ShowList(); return; }
                }

                p.Name = name;
                p.BrandId = brandId;
                p.ScentGroupId = scentId;
                p.ConcentrationId = concId;
                p.Gender = ddlGender.SelectedValue;
                p.Description = txtDescription.Text.Trim();
                p.ImageUrl = imageUrl;
                p.IsActive = chkActive.Checked;

                db.SaveChanges();
                id = p.ProductId;
            }

            if (isNew)
            {
                // Ở lại trang sửa để có thể thêm dung tích khác ngay
                ShowEdit(id);
                Msg(true, "Đã thêm sản phẩm với dung tích " + firstVolume + " ml. Nếu có dung tích khác, bạn thêm ở phần Biến thể bên dưới.");
            }
            else
            {
                ShowList();
                Msg(true, "Đã cập nhật sản phẩm.");
            }
        }

        private string SaveImage(out string error)
        {
            error = null;
            string ext = Path.GetExtension(fuImage.FileName).ToLowerInvariant();
            string[] allowed = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

            if (Array.IndexOf(allowed, ext) < 0)
            {
                error = "Chỉ chấp nhận ảnh JPG, PNG, WEBP hoặc GIF.";
                return null;
            }
            if (fuImage.PostedFile.ContentLength > 3 * 1024 * 1024)
            {
                error = "Ảnh quá lớn (tối đa 3MB).";
                return null;
            }

            string folder = Server.MapPath("~/Content/images/products");
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString("N") + ext;
            fuImage.SaveAs(Path.Combine(folder, fileName));
            return "~/Content/images/products/" + fileName;
        }

        private void ShowPreview(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                imgPreview.Visible = false;
                return;
            }
            imgPreview.ImageUrl = url;
            imgPreview.Visible = true;
        }

        // =====================================================================
        //  BIẾN THỂ
        // =====================================================================

        private void BindVariants(int productId)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var list = db.ProductVariants
                    .Where(v => v.ProductId == productId)
                    .OrderBy(v => v.VolumeMl)
                    .Select(v => new { v.VariantId, v.VolumeMl, v.Price, v.Stock })
                    .ToList();

                gvVariants.DataSource = list;
                gvVariants.DataBind();
            }
        }

        protected void btnAddVariant_Click(object sender, EventArgs e)
        {
            int productId = ToInt(hfProductId.Value);
            if (productId == 0) { Msg(false, "Hãy lưu sản phẩm trước khi thêm biến thể."); return; }

            int volume, stock = 0;
            decimal price;

            if (!int.TryParse(txtNewVolume.Text.Trim(), out volume) || volume <= 0)
            { Msg(false, "Dung tích phải là số nguyên dương (ml)."); return; }
            if (!ParseMoney(txtNewPrice.Text, out price) || price < 0)
            { Msg(false, "Giá không hợp lệ."); return; }
            if (txtNewStock.Text.Trim() != "" && (!int.TryParse(txtNewStock.Text.Trim(), out stock) || stock < 0))
            { Msg(false, "Tồn kho phải là số nguyên không âm."); return; }

            using (var db = new PerfumeShopDBEntities())
            {
                if (db.ProductVariants.Any(v => v.ProductId == productId && v.VolumeMl == volume))
                {
                    Msg(false, "Sản phẩm này đã có biến thể " + volume + " ml.");
                    return;
                }

                var v2 = new ProductVariant();
                v2.ProductId = productId;
                v2.VolumeMl = volume;
                v2.Price = price;
                v2.Stock = stock;
                db.ProductVariants.Add(v2);
                db.SaveChanges();
            }

            txtNewVolume.Text = "";
            txtNewPrice.Text = "";
            txtNewStock.Text = "";
            BindVariants(productId);
            Msg(true, "Đã thêm biến thể.");
        }

        protected void gvVariants_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvVariants.EditIndex = e.NewEditIndex;
            BindVariants(ToInt(hfProductId.Value));
        }

        protected void gvVariants_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvVariants.EditIndex = -1;
            BindVariants(ToInt(hfProductId.Value));
        }

        protected void gvVariants_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int productId = ToInt(hfProductId.Value);
            int variantId = Convert.ToInt32(gvVariants.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvVariants.Rows[e.RowIndex];

            string sVol = ((TextBox)row.FindControl("txtVolume")).Text.Trim();
            string sPrice = ((TextBox)row.FindControl("txtPrice")).Text;
            string sStock = ((TextBox)row.FindControl("txtStock")).Text.Trim();

            int volume, stock;
            decimal price;

            if (!int.TryParse(sVol, out volume) || volume <= 0) { Msg(false, "Dung tích phải là số nguyên dương (ml)."); return; }
            if (!ParseMoney(sPrice, out price) || price < 0) { Msg(false, "Giá không hợp lệ."); return; }
            if (!int.TryParse(sStock, out stock) || stock < 0) { Msg(false, "Tồn kho phải là số nguyên không âm."); return; }

            using (var db = new PerfumeShopDBEntities())
            {
                if (db.ProductVariants.Any(v => v.ProductId == productId && v.VolumeMl == volume && v.VariantId != variantId))
                {
                    Msg(false, "Sản phẩm này đã có biến thể " + volume + " ml.");
                    return;
                }

                var v2 = db.ProductVariants.Find(variantId);
                if (v2 != null)
                {
                    v2.VolumeMl = volume;
                    v2.Price = price;
                    v2.Stock = stock;
                    db.SaveChanges();
                }
            }

            gvVariants.EditIndex = -1;
            BindVariants(productId);
            Msg(true, "Đã cập nhật biến thể.");
        }

        protected void gvVariants_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int productId = ToInt(hfProductId.Value);
            int variantId = Convert.ToInt32(gvVariants.DataKeys[e.RowIndex].Value);

            using (var db = new PerfumeShopDBEntities())
            {
                if (db.OrderDetails.Any(d => d.VariantId == variantId))
                {
                    Msg(false, "Biến thể này đã có trong đơn hàng nên không thể xóa. Bạn có thể đặt tồn kho về 0.");
                    return;
                }

                var v2 = db.ProductVariants.Find(variantId);
                if (v2 != null)
                {
                    db.ProductVariants.Remove(v2);
                    db.SaveChanges();
                }
            }

            gvVariants.EditIndex = -1;
            BindVariants(productId);
            Msg(true, "Đã xóa biến thể.");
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

        private static int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }

        private static bool ParseMoney(string s, out decimal value)
        {
            s = (s ?? "").Trim().Replace(".", "").Replace(",", "").Replace(" ", "").Replace("₫", "");
            return decimal.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static void Select(DropDownList ddl, object value)
        {
            ddl.ClearSelection();
            var item = ddl.Items.FindByValue(Convert.ToString(value));
            if (item != null) item.Selected = true;
            else if (ddl.Items.Count > 0) ddl.SelectedIndex = 0;
        }

        protected string Vnd(object value)
        {
            decimal d = Convert.ToDecimal(value ?? 0);
            return d.ToString("N0", Vi) + " ₫";
        }

        protected string PriceFrom(object value)
        {
            if (value == null || value == DBNull.Value) return "—";
            return Vnd(value);
        }

        protected string Img(object url)
        {
            string u = Convert.ToString(url);
            if (string.IsNullOrWhiteSpace(u))
                return "data:image/svg+xml;charset=utf-8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='48' height='48'%3E%3Crect width='48' height='48' fill='%23e9ecef'/%3E%3C/svg%3E";
            return u.StartsWith("~") ? ResolveUrl(u) : u;
        }
    }
}
