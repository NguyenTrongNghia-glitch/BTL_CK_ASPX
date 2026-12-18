<%@ Page Title="Sản phẩm - PerfumeShop Admin" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="PerfumeShop.Admin.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .gv-pager table { margin: .75rem auto; }
        .gv-pager td a, .gv-pager td span {
            display: inline-block; padding: .3rem .65rem; margin: 0 2px;
            border: 1px solid #dee2e6; border-radius: .375rem;
            text-decoration: none; color: #0d6efd; background: #fff;
        }
        .gv-pager td span { background: #0d6efd; color: #fff; border-color: #0d6efd; }
        .thumb { width: 48px; height: 48px; object-fit: cover; border-radius: .5rem; border: 1px solid #e5e8ee; }
        .preview { max-height: 220px; }
        .img-box { width: 100%; max-width: 220px; height: 220px; border: 1px solid #dee2e6; border-radius: .5rem; background: #f8f9fa; display: flex; align-items: center; justify-content: center; overflow: hidden; }
        .img-box img { max-width: 100%; max-height: 100%; object-fit: contain; display: none; }
        .img-box.has-img img { display: block; }
        .img-box.has-img .img-empty { display: none; }
        .img-box .img-empty { color: #6c757d; font-size: .875rem; padding: .5rem; text-align: center; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Literal ID="litMsg" runat="server"></asp:Literal>
    <asp:HiddenField ID="hfProductId" runat="server" Value="0" />

    <!-- ===================== DANH SÁCH ===================== -->
    <asp:Panel ID="pnlList" runat="server">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <h4 class="mb-0">Quản lý sản phẩm</h4>
            <asp:LinkButton ID="btnAdd" runat="server" CssClass="btn btn-primary" OnClick="btnAdd_Click">
                <i class="bi bi-plus-lg me-1"></i> Thêm sản phẩm
            </asp:LinkButton>
        </div>

        <!-- Bộ lọc -->
        <div class="card border-0 shadow-sm mb-3">
            <div class="card-body">
                <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnFilter">
                    <div class="row g-2">
                        <div class="col-12 col-lg-3">
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Tìm theo tên sản phẩm..."></asp:TextBox>
                        </div>
                        <div class="col-6 col-lg-2">
                            <asp:DropDownList ID="ddlBrandFilter" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-6 col-lg-2">
                            <asp:DropDownList ID="ddlScentFilter" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-6 col-lg-2">
                            <asp:DropDownList ID="ddlConcFilter" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-6 col-lg-1">
                            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select">
                                <asp:ListItem Value="" Text="Tất cả"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Đang bán"></asp:ListItem>
                                <asp:ListItem Value="0" Text="Đã ẩn"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-12 col-lg-2 d-flex gap-2">
                            <asp:Button ID="btnFilter" runat="server" Text="Lọc" CssClass="btn btn-dark flex-fill" OnClick="btnFilter_Click" />
                            <asp:Button ID="btnReset" runat="server" Text="Đặt lại" CssClass="btn btn-outline-secondary flex-fill" OnClick="btnReset_Click" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>

        <!-- Bảng sản phẩm -->
        <div class="card border-0 shadow-sm">
            <div class="table-responsive">
                <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="false" DataKeyNames="ProductId"
                    CssClass="table table-hover align-middle mb-0" GridLines="None"
                    AllowPaging="true" PageSize="10"
                    OnPageIndexChanging="gvProducts_PageIndexChanging"
                    OnRowCommand="gvProducts_RowCommand"
                    EmptyDataText="Không tìm thấy sản phẩm nào.">
                    <HeaderStyle CssClass="table-light" />
                    <PagerStyle CssClass="gv-pager" HorizontalAlign="Center" />
                    <EmptyDataRowStyle CssClass="text-center text-muted" />
                    <Columns>
                        <asp:TemplateField HeaderText="Ảnh">
                            <ItemTemplate>
                                <img class="thumb" alt="" src="<%# Img(Eval("ImageUrl")) %>" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Sản phẩm">
                            <ItemTemplate>
                                <div class="fw-semibold"><%#: Eval("Name") %></div>
                                <div class="small text-muted"><%#: Eval("Brand") %> &middot; <%#: Eval("Concentration") %></div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Nhóm hương">
                            <ItemTemplate><%#: Eval("ScentGroup") %></ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Giới tính">
                            <ItemTemplate><%#: Eval("Gender") %></ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Giá từ">
                            <ItemTemplate><%# PriceFrom(Eval("MinPrice")) %></ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Biến thể / Tồn kho">
                            <ItemTemplate>
                                <%# Eval("VariantCount") %> biến thể &middot; tồn <%# Eval("Stock") %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <span class="badge <%# Convert.ToBoolean(Eval("IsActive")) ? "bg-success" : "bg-secondary" %>">
                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Đang bán" : "Đã ẩn" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="EditProduct" CommandArgument='<%# Eval("ProductId") %>'
                                    CssClass="btn btn-sm btn-outline-primary" ToolTip="Sửa"><i class="bi bi-pencil"></i></asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="ToggleProduct" CommandArgument='<%# Eval("ProductId") %>'
                                    CssClass="btn btn-sm btn-outline-secondary" ToolTip="Ẩn / hiện"><i class="bi bi-eye"></i></asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="DeleteProduct" CommandArgument='<%# Eval("ProductId") %>'
                                    CssClass="btn btn-sm btn-outline-danger" ToolTip="Xóa"
                                    OnClientClick="return confirm('Xóa sản phẩm này? Hành động không thể hoàn tác.');"><i class="bi bi-trash"></i></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>

    <!-- ===================== THÊM / SỬA ===================== -->
    <asp:Panel ID="pnlEdit" runat="server" Visible="false">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <h4 class="mb-0"><asp:Literal ID="litEditTitle" runat="server"></asp:Literal></h4>
            <asp:LinkButton ID="btnBack" runat="server" CssClass="btn btn-outline-secondary" OnClick="btnCancel_Click">
                <i class="bi bi-arrow-left me-1"></i> Về danh sách
            </asp:LinkButton>
        </div>

        <div class="row g-3">
            <!-- Thông tin chính -->
            <div class="col-12 col-lg-8">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-header bg-white border-0 pt-3"><h6 class="mb-0">Thông tin sản phẩm</h6></div>
                    <div class="card-body">
                        <div class="mb-3">
                            <label class="form-label">Tên sản phẩm <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox>
                        </div>
                        <div class="row g-3 mb-3">
                            <div class="col-md-6">
                                <label class="form-label">Thương hiệu <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlBrand" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label">Giới tính</label>
                                <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="Nam" Text="Nam"></asp:ListItem>
                                    <asp:ListItem Value="Nữ" Text="Nữ"></asp:ListItem>
                                    <asp:ListItem Value="Unisex" Text="Unisex"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label">Nhóm hương <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlScentGroup" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label">Nồng độ <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlConcentration" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>
                        </div>
                        <%-- Chỉ hiện khi THÊM MỚI: nhập luôn dung tích, giá, tồn kho cùng lúc với thông tin sản phẩm --%>
                        <asp:Panel ID="pnlFirstVariant" runat="server" CssClass="mb-3">
                            <div class="row g-3">
                                <div class="col-md-4">
                                    <label class="form-label">Dung tích (ml) <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtFirstVolume" runat="server" CssClass="form-control" MaxLength="6" placeholder="vd: 100"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Giá (₫) <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtFirstPrice" runat="server" CssClass="form-control" MaxLength="15" placeholder="vd: 2500000"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Tồn kho <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtFirstStock" runat="server" CssClass="form-control" MaxLength="6" placeholder="vd: 20"></asp:TextBox>
                                </div>
                                <div class="col-12 form-text mt-1">Muốn thêm dung tích khác (50ml, 100ml...) thì thêm trong phần Biến thể sau khi lưu.</div>
                            </div>
                        </asp:Panel>
                        <div>
                            <label class="form-label">Mô tả</label>
                            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Ảnh + trạng thái -->
            <div class="col-12 col-lg-4">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-header bg-white border-0 pt-3"><h6 class="mb-0">Hình ảnh &amp; trạng thái</h6></div>
                    <div class="card-body">
                        <div class="img-box mb-3">
                            <asp:Image ID="imgPreview" runat="server" AlternateText="Ảnh xem trước" />
                            <span class="img-empty">Chưa có ảnh</span>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Tải ảnh lên</label>
                            <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png,.webp,.gif" />
                            <div class="form-text">JPG, PNG, WEBP, GIF - tối đa 3MB.</div>
                            <button type="button" id="imgPickerClear" class="btn btn-sm btn-outline-secondary mt-2" style="display:none">Bỏ chọn file</button>
                            <div id="imgPickerMsg" class="form-text"></div>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">hoặc dán đường dẫn ảnh</label>
                            <asp:TextBox ID="txtImageUrl" runat="server" CssClass="form-control" placeholder="https://... hoặc ~/Content/images/..."></asp:TextBox>
                        </div>
                        <asp:CheckBox ID="chkActive" runat="server" Text=" Đang bán (hiển thị trên website)" Checked="true" />
                    </div>
                </div>
            </div>
        </div>

        <div class="mt-3 d-flex gap-2">
            <asp:Button ID="btnSave" runat="server" Text="Lưu sản phẩm" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="Hủy" CssClass="btn btn-outline-secondary" OnClick="btnCancel_Click" />
        </div>

        <!-- Biến thể -->
        <asp:Panel ID="pnlVariantCard" runat="server" CssClass="card border-0 shadow-sm mt-4" Visible="false">
            <div class="card-header bg-white border-0 pt-3"><h6 class="mb-0">Biến thể (dung tích / giá / tồn kho)</h6></div>

            <asp:Panel ID="pnlVariants" runat="server" Visible="false">
                <div class="table-responsive">
                    <asp:GridView ID="gvVariants" runat="server" AutoGenerateColumns="false" DataKeyNames="VariantId"
                        CssClass="table table-hover align-middle mb-0" GridLines="None"
                        ShowHeaderWhenEmpty="true" EmptyDataText="Chưa có biến thể nào."
                        OnRowEditing="gvVariants_RowEditing" OnRowCancelingEdit="gvVariants_RowCancelingEdit"
                        OnRowUpdating="gvVariants_RowUpdating" OnRowDeleting="gvVariants_RowDeleting">
                        <HeaderStyle CssClass="table-light" />
                        <EmptyDataRowStyle CssClass="text-center text-muted" />
                        <Columns>
                            <asp:TemplateField HeaderText="Dung tích (ml)">
                                <ItemTemplate><%# Eval("VolumeMl") %> ml</ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtVolume" runat="server" CssClass="form-control form-control-sm" Text='<%# Eval("VolumeMl") %>'></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Giá (₫)">
                                <ItemTemplate><%# Vnd(Eval("Price")) %></ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control form-control-sm" Text='<%# Convert.ToDecimal(Eval("Price")).ToString("0") %>'></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tồn kho">
                                <ItemTemplate><%# Eval("Stock") %></ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtStock" runat="server" CssClass="form-control form-control-sm" Text='<%# Eval("Stock") %>'></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField ItemStyle-CssClass="text-end text-nowrap">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="Edit" CssClass="btn btn-sm btn-outline-primary" ToolTip="Sửa"><i class="bi bi-pencil"></i></asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="Delete" CssClass="btn btn-sm btn-outline-danger" ToolTip="Xóa"
                                        OnClientClick="return confirm('Xóa biến thể này?');"><i class="bi bi-trash"></i></asp:LinkButton>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:LinkButton runat="server" CommandName="Update" CssClass="btn btn-sm btn-success">Lưu</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="Cancel" CssClass="btn btn-sm btn-outline-secondary">Hủy</asp:LinkButton>
                                </EditItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="card-body border-top">
                    <div class="row g-2 align-items-end">
                        <div class="col-6 col-md-3">
                            <label class="form-label small mb-1">Dung tích (ml)</label>
                            <asp:TextBox ID="txtNewVolume" runat="server" CssClass="form-control" placeholder="vd: 50"></asp:TextBox>
                        </div>
                        <div class="col-6 col-md-3">
                            <label class="form-label small mb-1">Giá (₫)</label>
                            <asp:TextBox ID="txtNewPrice" runat="server" CssClass="form-control" placeholder="vd: 2500000"></asp:TextBox>
                        </div>
                        <div class="col-6 col-md-3">
                            <label class="form-label small mb-1">Tồn kho</label>
                            <asp:TextBox ID="txtNewStock" runat="server" CssClass="form-control" placeholder="vd: 20"></asp:TextBox>
                        </div>
                        <div class="col-6 col-md-3">
                            <asp:Button ID="btnAddVariant" runat="server" Text="Thêm biến thể" CssClass="btn btn-dark w-100" OnClick="btnAddVariant_Click" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>

    </asp:Panel>

    <script>
    (function () {
        var file = document.getElementById('<%= fuImage.ClientID %>');
        var txt  = document.getElementById('<%= txtImageUrl.ClientID %>');
        var img  = document.getElementById('<%= imgPreview.ClientID %>');
        var msg  = document.getElementById('imgPickerMsg');
        var clr  = document.getElementById('imgPickerClear');
        if (!file || !txt || !img) return;          // form đang ẩn (chế độ danh sách)

        var box = img.parentNode;
        var empty = box.querySelector('.img-empty');
        var root = '<%= ResolveUrl("~/") %>';
        var maxBytes = 3 * 1024 * 1024;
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
            if (f.size > maxBytes) { clearFile(); say('Ảnh quá lớn (tối đa 3MB).', true); return; }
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
