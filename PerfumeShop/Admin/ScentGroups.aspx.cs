using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace PerfumeShop.Admin
{
    public partial class ScentGroups : System.Web.UI.Page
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
                var data = db.ScentGroups
                    .OrderBy(s => s.Name)
                    .Select(s => new
                    {
                        s.ScentGroupId,
                        s.Name,
                        ProductCount = s.Products.Count()
                    })
                    .ToList();

                // Xóa dòng cuối của trang cuối thì lùi về trang trước, tránh hiện trang trống
                int maxPage = Math.Max(0, (data.Count - 1) / gvScents.PageSize);
                if (gvScents.PageIndex > maxPage) gvScents.PageIndex = maxPage;

                gvScents.DataSource = data;
                gvScents.DataBind();
            }
        }

        private void ResetForm()
        {
            hfId.Value = "0";
            litFormTitle.Text = "Thêm nhóm hương";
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
            if (name == "") { Msg(false, "Vui lòng nhập tên nhóm hương."); return; }

            int id = ToInt(hfId.Value);

            using (var db = new PerfumeShopDBEntities())
            {
                if (db.ScentGroups.Any(s => s.Name == name && s.ScentGroupId != id))
                {
                    Msg(false, "Nhóm hương \"" + name + "\" đã tồn tại.");
                    return;
                }

                ScentGroup scent;
                if (id == 0)
                {
                    scent = new ScentGroup();
                    db.ScentGroups.Add(scent);
                }
                else
                {
                    scent = db.ScentGroups.Find(id);
                    if (scent == null) { Msg(false, "Không tìm thấy nhóm hương."); ResetForm(); BindGrid(); return; }
                }

                scent.Name = name;
                db.SaveChanges();
            }

            Msg(true, id == 0 ? "Đã thêm nhóm hương." : "Đã cập nhật nhóm hương.");
            ResetForm();
            BindGrid();
        }

        protected void gvScents_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvScents.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void gvScents_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            if (e.CommandName == "EditScent")
            {
                using (var db = new PerfumeShopDBEntities())
                {
                    var s = db.ScentGroups.Find(id);
                    if (s == null) return;

                    hfId.Value = id.ToString();
                    litFormTitle.Text = "Sửa nhóm hương #" + id;
                    btnSave.Text = "Lưu thay đổi";
                    txtName.Text = s.Name;
                }
            }
            else if (e.CommandName == "DeleteScent")
            {
                using (var db = new PerfumeShopDBEntities())
                {
                    var s = db.ScentGroups.Find(id);
                    if (s == null) return;

                    int n = db.Products.Count(p => p.ScentGroupId == id);
                    if (n > 0)
                    {
                        Msg(false, "Nhóm hương \"" + s.Name + "\" đang có " + n + " sản phẩm nên không thể xóa. Hãy chuyển các sản phẩm sang nhóm khác trước.");
                        return;
                    }

                    db.ScentGroups.Remove(s);
                    db.SaveChanges();
                }

                if (ToInt(hfId.Value) == id) ResetForm();
                Msg(true, "Đã xóa nhóm hương.");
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
