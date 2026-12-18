<%@ Page Title="Thương hiệu - PerfumeShop Admin" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Brands.aspx.cs" Inherits="PerfumeShop.Admin.Brands" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .thumb { width: 44px; height: 44px; object-fit: contain; border-radius: .5rem; border: 1px solid #e5e8ee; background: #fff; }
        .logo-preview { max-height: 90px; }
        .img-box { width: 100%; max-width: 220px; height: 150px; border: 1px solid #dee2e6; border-radius: .5rem; background: #f8f9fa; display: flex; align-items: center; justify-content: center; overflow: hidden; }
        .img-box img { max-width: 100%; max-height: 100%; object-fit: contain; display: none; }
        .img-box.has-img img { display: block; }
        .img-box.has-img .img-empty { display: none; }
        .img-box .img-empty { color: #6c757d; font-size: .875rem; padding: .5rem; text-align: center; }
        .gv-pager table { margin: .75rem auto; }
        .gv-pager td a, .gv-pager td span {
            display: inline-block; padding: .3rem .65rem; margin: 0 2px;
            border: 1px solid #dee2e6; border-radius: .375rem;
            text-decoration: none; color: #0d6efd; background: #fff;
        }
        .gv-pager td span { background: #0d6efd; color: #fff; border-color: #0d6efd; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h4 class="mb-4">Quản lý thương hiệu</h4>

    <asp:Literal ID="litMsg" runat="server"></asp:Literal>
    <asp:HiddenField ID="hfId" runat="server" Value="0" />

    <div class="row g-3">

        <!-- FORM THÊM / SỬA -->
        <div class="col-12 col-lg-4">
            <div class="card border-0 shadow-sm">
                <div class="card-header bg-white border-0 pt-3">
                    <h6 class="mb-0"><asp:Literal ID="litFormTitle" runat="server"></asp:Literal></h6>
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label">Tên thương hiệu <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Quốc gia</label>
                        <asp:TextBox ID="txtCountry" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Logo</label>
                        <div class="img-box mb-2">
                            <asp:Image ID="imgLogo" runat="server" AlternateText="Logo xem trước" />
                            <span class="img-empty">Chưa có ảnh</span>
                        </div>
                        <asp:FileUpload ID="fuLogo" runat="server" CssClass="form-control mb-2" accept=".jpg,.jpeg,.png,.webp,.gif" />
                        <asp:TextBox ID="txtLogoUrl" runat="server" CssClass="form-control" placeholder="hoặc dán đường dẫn logo"></asp:TextBox>
                        <div class="form-text">Ảnh tối đa 2MB.</div>
                        <button type="button" id="imgPickerClear" class="btn btn-sm btn-outline-secondary mt-2" style="display:none">Bỏ chọn file</button>
                        <div id="imgPickerMsg" class="form-text"></div>
                    </div>
                    <div class="mb-3">
                        <asp:CheckBox ID="chkActive" runat="server" Text=" Đang hoạt động" Checked="true" />
                    </div>
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnSave" runat="server" Text="Thêm mới" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Làm mới form" CssClass="btn btn-outline-secondary" OnClick="btnCancel_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- DANH SÁCH -->
        <div class="col-12 col-lg-8">
            <div class="card border-0 shadow-sm">
                <div class="table-responsive">
                    <asp:GridView ID="gvBrands" runat="server" AutoGenerateColumns="false" DataKeyNames="BrandId"
                        CssClass="table table-hover align-middle mb-0" GridLines="None"
                        AllowPaging="true" PageSize="5"
                        OnPageIndexChanging="gvBrands_PageIndexChanging"
                        OnRowCommand="gvBrands_RowCommand"
                        EmptyDataText="Chưa có thương hiệu nào.">
                        <HeaderStyle CssClass="table-light" />
                        <PagerStyle CssClass="gv-pager" HorizontalAlign="Center" />
                        <EmptyDataRowStyle CssClass="text-center text-muted" />
                        <Columns>
                            <asp:TemplateField HeaderText="Logo">
                                <ItemTemplate>
                                    <img class="thumb" alt="" src="<%# Img(Eval("LogoUrl")) %>" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thương hiệu">
                                <ItemTemplate><span class="fw-semibold"><%#: Eval("BrandName") %></span></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Quốc gia">
                                <ItemTemplate><%#: Eval("Country") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Số sản phẩm">
                                <ItemTemplate><%# Eval("ProductCount") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Trạng thái">
                                <ItemTemplate>
                                    <span class="badge <%# Convert.ToBoolean(Eval("IsActive")) ? "bg-success" : "bg-secondary" %>">
                                        <%# Convert.ToBoolean(Eval("IsActive")) ? "Hoạt động" : "Đã ẩn" %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="EditBrand" CommandArgument='<%# Eval("BrandId") %>'
                                        CssClass="btn btn-sm btn-outline-primary" ToolTip="Sửa"><i class="bi bi-pencil"></i></asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="DeleteBrand" CommandArgument='<%# Eval("BrandId") %>'
                                        CssClass="btn btn-sm btn-outline-danger" ToolTip="Xóa"
                                        OnClientClick="return confirm('Xóa thương hiệu này?');"><i class="bi bi-trash"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

    </div>

    <script>
    (function () {
        var file = document.getElementById('<%= fuLogo.ClientID %>');
        var txt  = document.getElementById('<%= txtLogoUrl.ClientID %>');
        var img  = document.getElementById('<%= imgLogo.ClientID %>');
        var msg  = document.getElementById('imgPickerMsg');
        var clr  = document.getElementById('imgPickerClear');
        if (!file || !txt || !img) return;          // form đang ẩn (chế độ danh sách)

        var box = img.parentNode;
        var empty = box.querySelector('.img-empty');
        var root = '<%= ResolveUrl("~/") %>';
        var maxBytes = 2 * 1024 * 1024;
        var okExt = /\.(jpe?g|png|webp|gif)$/i;
        var orig = txt.value.trim();                // đường dẫn đang lưu (khi sửa)
        var before = txt.value;                     // giá trị ô đường dẫn trước khi chọn file
        var objUrl = null, timer = null;

        function say(text, bad) {
            msg.textContent = text;
            msg.className = 'form-text ' + (bad ? 'text-danger' : 'text-muted');
        }
        function resolve(u) {
            u = u.trim();
            return u.indexOf('~/') === 0 ? root + u.substring(2) : u;
        }
        function setEmpty(t) { empty.textContent = t; box.classList.remove('has-img'); }
        function setSrc(src) {
            if (!src) { img.removeAttribute('src'); setEmpty('Chưa có ảnh'); return; }
            setEmpty('Đang tải ảnh...');
            img.src = src;
        }
        img.onload  = function () { if (img.getAttribute('src')) box.classList.add('has-img'); };
        img.onerror = function () { if (img.getAttribute('src')) setEmpty('Không tải được ảnh'); };

        // Chỉ được chọn 1 trong 2: chọn file thì khóa ô đường dẫn, gõ đường dẫn mới thì khóa ô chọn file
        function sync() {
            var hasFile = file.files && file.files.length > 0;
            var t = txt.value.trim();
            txt.readOnly = hasFile;
            file.disabled = (!hasFile && t !== '' && t !== orig);
            clr.style.display = hasFile ? 'inline-block' : 'none';
            if (hasFile) say('Đang dùng ảnh tải lên, ô đường dẫn tạm khóa. Bấm "Bỏ chọn file" để dùng đường dẫn.', false);
            else if (file.disabled) say('Đang dùng đường dẫn ảnh. Muốn tải ảnh lên thì xóa hoặc trả ô đường dẫn về như cũ.', false);
            else say('', false);
        }
        function clearFile() {
            file.value = '';
            if (objUrl) { URL.revokeObjectURL(objUrl); objUrl = null; }
            txt.value = before;
            setSrc(resolve(txt.value));
            sync();
        }

        file.addEventListener('change', function () {
            var f = file.files && file.files[0];
            if (!f) { clearFile(); return; }
            if (!okExt.test(f.name)) { clearFile(); say('Chỉ chấp nhận ảnh JPG, PNG, WEBP hoặc GIF.', true); return; }
            if (f.size > maxBytes) { clearFile(); say('Ảnh quá lớn (tối đa 2MB).', true); return; }
            before = txt.value;
            if (objUrl) URL.revokeObjectURL(objUrl);
            objUrl = URL.createObjectURL(f);
            setSrc(objUrl);
            sync();
        });
        clr.addEventListener('click', clearFile);

        txt.addEventListener('input', function () {
            sync();
            clearTimeout(timer);
            timer = setTimeout(function () { setSrc(resolve(txt.value)); }, 400);
        });

        // Khởi tạo: hiện ảnh theo ô đường dẫn (khi sửa là ảnh đang lưu)
        setSrc(resolve(txt.value));
        sync();
    })();
    </script>

</asp:Content>
