using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace PerfumeShop.Admin
{
    public partial class Concentrations : System.Web.UI.Page
    {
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
                var data = db.Concentrations
                    .OrderBy(c => c.Name)
                    .Select(c => new
                    {
                        c.ConcentrationId,
                        c.Name,
                        ProductCount = c.Products.Count()
                    })
                    .ToList();

                // Xóa dòng cuối của trang cuối thì lùi về trang trước, tránh hiện trang trống
                int maxPage = Math.Max(0, (data.Count - 1) / gvConcs.PageSize);
                if (gvConcs.PageIndex > maxPage) gvConcs.PageIndex = maxPage;

                gvConcs.DataSource = data;
                gvConcs.DataBind();
            }
        }

        private void ResetForm()
        {
            hfId.Value = "0";
            litFormTitle.Text = "Thêm nồng độ";
            btnSave.Text = "Thêm mới";
            txtName.Text = "";
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (name == "") { Msg(false, "Vui lòng nhập tên nồng độ."); return; }

            int id = ToInt(hfId.Value);

            using (var db = new PerfumeShopDBEntities())
            {
                if (db.Concentrations.Any(c => c.Name == name && c.ConcentrationId != id))
                {
                    Msg(false, "Nồng độ \"" + name + "\" đã tồn tại.");
                    return;
                }

                Concentration conc;
                if (id == 0)
                {
                    conc = new Concentration();
                    db.Concentrations.Add(conc);
                }
                else
                {
                    conc = db.Concentrations.Find(id);
                    if (conc == null) { Msg(false, "Không tìm thấy nồng độ."); ResetForm(); BindGrid(); return; }
                }

                conc.Name = name;
                db.SaveChanges();
            }

            Msg(true, id == 0 ? "Đã thêm nồng độ." : "Đã cập nhật nồng độ.");
            ResetForm();
            BindGrid();
        }

        protected void gvConcs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvConcs.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void gvConcs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            if (e.CommandName == "EditConc")
            {
                using (var db = new PerfumeShopDBEntities())
                {
                    var c = db.Concentrations.Find(id);
                    if (c == null) return;

                    hfId.Value = id.ToString();
                    litFormTitle.Text = "Sửa nồng độ #" + id;
                    btnSave.Text = "Lưu thay đổi";
                    txtName.Text = c.Name;
                }
            }
            else if (e.CommandName == "DeleteConc")
            {
                using (var db = new PerfumeShopDBEntities())
                {
                    var c = db.Concentrations.Find(id);
                    if (c == null) return;

                    int n = db.Products.Count(p => p.ConcentrationId == id);
                    if (n > 0)
                    {
                        Msg(false, "Nồng độ \"" + c.Name + "\" đang có " + n + " sản phẩm nên không thể xóa. Hãy chuyển các sản phẩm sang nồng độ khác trước.");
                        return;
                    }

                    db.Concentrations.Remove(c);
                    db.SaveChanges();
                }

                if (ToInt(hfId.Value) == id) ResetForm();
                Msg(true, "Đã xóa nồng độ.");
                BindGrid();
            }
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
    }
}
