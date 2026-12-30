<%@ Page Title="Thông tin homestay" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="HomestaySua.aspx.cs" Inherits="Presentation.Admin.HomestaySua" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .hai-cot { display: grid; grid-template-columns: 3fr 2fr; gap: 16px; align-items: start }
        .luoi { display: grid; grid-template-columns: 1fr 1fr; gap: 0 14px }
        .o { display: block; margin-bottom: 12px; font-weight: 600; font-size: 13px }
        .o input, .o select, .o textarea { display: block; width: 100%; margin-top: 5px; font-weight: 400 }
        .tien-nghi { width: 100% }
        .tien-nghi label { margin-left: 6px }
        .anh { display: block; width: 100%; height: 220px; object-fit: cover; border-radius: 12px; margin-bottom: 12px }
        #oLink input, #oFile input { width: 100% }
        @media(max-width:1100px) { .hai-cot { grid-template-columns: 1fr } }
        @media(max-width:600px) { .luoi { grid-template-columns: 1fr } }
    </style>

    <div class="head">
        <div>
            <a href="Homestay.aspx">← Danh sách homestay</a>
            <% int ma; if (int.TryParse(Request.QueryString["id"], out ma) && ma > 0) { %><small>Mã #<%= ma %></small><% } %>
        </div>
        <div>
            <a class="btn" href="Homestay.aspx">Hủy</a>
            <asp:Button ID="btnLuu" runat="server" Text="Lưu thay đổi" CssClass="pri" OnClick="btnLuu_Click" />
        </div>
    </div>
    <p><asp:Label ID="lblLoi" runat="server" ForeColor="#b42318" EnableViewState="false" /></p>

    <div class="hai-cot">
        <div>
            <div class="box">
                <h3>Thông tin cơ bản</h3>
                <label class="o">Tên homestay<asp:TextBox ID="txtTen" runat="server" MaxLength="150" placeholder="Nhập tên homestay" /></label>
                <div class="luoi">
                <label class="o">Loại homestay<asp:DropDownList ID="ddlLoai" runat="server" DataValueField="MaLoai" DataTextField="TenLoai" /></label>
                <label class="o">Khu vực<asp:TextBox ID="txtKhuVuc" runat="server" MaxLength="100" placeholder="VD: Đà Lạt, Vũng Tàu" /></label>
                </div>
                <label class="o">Địa chỉ chi tiết<asp:TextBox ID="txtDiaChi" runat="server" MaxLength="255" placeholder="Số nhà, đường, phường/xã" /></label>
            </div>
            <div class="box">
                <h3>Giá và sức chứa</h3>
                <div class="luoi">
                <label class="o">Giá mỗi đêm (đ)<asp:TextBox ID="txtGia" runat="server" TextMode="Number" min="1" /></label>
                <label class="o">Số khách tối đa<asp:TextBox ID="txtKhach" runat="server" TextMode="Number" min="1" /></label>
                <label class="o">Phòng ngủ<asp:TextBox ID="txtNgu" runat="server" TextMode="Number" min="0" /></label>
                <label class="o">Phòng tắm<asp:TextBox ID="txtTam" runat="server" TextMode="Number" min="0" /></label>
                </div>
            </div>
            <div class="box">
                <h3>Tiện nghi</h3>
                <asp:CheckBoxList ID="cblTienNghi" runat="server" CssClass="tien-nghi"
                    DataValueField="MaTienNghi" DataTextField="TenTienNghi"
                    RepeatColumns="2" />
            </div>
            <div class="box">
                <h3>Mô tả homestay</h3>
                <label class="o">Mô tả (tối đa 2000 ký tự)<asp:TextBox ID="txtMoTa" runat="server" TextMode="MultiLine" Rows="5" maxlength="2000" /></label>
            </div>
        </div>

        <div>
            <div class="box">
                <h3>Ảnh đại diện</h3>
                <asp:Image ID="imgCu" runat="server" Visible="false" CssClass="anh" />
                <img id="xemTruoc" class="anh" alt="Ảnh xem trước" style="display:none" />
                <asp:RadioButtonList ID="rblNguon" runat="server" RepeatDirection="Horizontal" onchange="doiNguon()">
                    <asp:ListItem Value="file" Selected="True">Tải từ máy</asp:ListItem>
                    <asp:ListItem Value="link">Dán link</asp:ListItem>
                </asp:RadioButtonList>
                <div id="oFile">
                    <small>JPG hoặc PNG, tối đa 2 MB</small>
                    <asp:FileUpload ID="fuAnh" runat="server" accept=".jpg,.jpeg,.png" onchange="chonFile(this)" />
                </div>
                <div id="oLink"><asp:TextBox ID="txtLink" runat="server" placeholder="https://..." oninput="doiNguon()" /></div>
            </div>
            <div class="box">
                <h3>Trạng thái hiển thị</h3>
                <asp:CheckBox ID="chkHoatDong" runat="server" Text=" Đang hoạt động" Checked="true" />
                <small>Bỏ chọn để tạm ngừng nhận khách, lịch sử đơn vẫn được giữ.</small>
            </div>
        </div>
    </div>

    <script>
var anhTam = '';
function hienThu(nguon) {
    var thu = document.getElementById('xemTruoc');
    var cu = document.querySelector('img.anh:not(#xemTruoc)');
    if (nguon) thu.src = nguon;
    thu.style.display = nguon ? '' : 'none';
    if (cu) cu.style.display = nguon ? 'none' : '';
}
function doiNguon() {
    var chon = document.querySelector('input[name$="rblNguon"]:checked').value;
    document.getElementById('oLink').style.display = chon === 'link' ? '' : 'none';
    document.getElementById('oFile').style.display = chon === 'file' ? '' : 'none';
    var link = document.querySelector('#oLink input').value.trim();
    hienThu(chon === 'file' ? anhTam : chon === 'link' && /^https?:\/\//i.test(link) ? link : '');
}
function chonFile(o) {
    var f = o.files[0];
    if (f && f.size > 2 * 1024 * 1024) { alert('Ảnh tối đa 2 MB'); o.value = ''; f = null; }
    anhTam = f ? URL.createObjectURL(f) : '';
    doiNguon();
}
doiNguon();
</script>
</asp:Content>
