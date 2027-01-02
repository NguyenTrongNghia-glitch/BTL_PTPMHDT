<%@ Page Title="Quản lý Tài khoản" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="TaiKhoan.aspx.cs" Inherits="Presentation.Admin.TaiKhoan" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:HiddenField ID="hfMa" runat="server" />
    <asp:HiddenField ID="hfTab" runat="server" />
    <asp:HiddenField ID="hfTim" runat="server" />

    <div class="tk">
        <div class="tk-dau">
            <p>Xem thông tin, khóa / mở khóa hoặc xóa tài khoản khách hàng</p>
            <input type="search" id="tkTim" placeholder="Tìm tên, username, email, SĐT..." aria-label="Tìm tài khoản" />
        </div>

        <div id="tkKpi" class="tk-kpi"></div>

        <div class="tk-khung">
            <div class="tk-tabs">
                <div id="tkTabs"></div>
                <span id="tkTom"></span>
            </div>
            <div class="tk-hai">
                <div class="tk-trai">
                    <div class="tk-tieude"><span>Danh sách tài khoản</span><b id="tkDem">0</b></div>
                    <div id="tkDs" class="tk-ds"></div>
                    <nav id="tkTrang" class="pager-bar" aria-label="Phân trang"></nav>
                </div>
                <div id="tkChiTiet" class="tk-phai"></div>
            </div>
        </div>

        <dialog id="tkHoi" class="hs-dlg">
            <h3 id="tkHoiTieuDe"></h3>
            <p id="tkHoiNoiDung"></p>
            <div>
                <button type="button" onclick="this.closest('dialog').close()">Hủy bỏ</button>
                <asp:Button ID="btnKhoa" runat="server" Text="Khóa tài khoản" CssClass="hs-xacnhan" OnClick="btnKhoa_Click" />
                <asp:Button ID="btnMoKhoa" runat="server" Text="Mở khóa" CssClass="pri" OnClick="btnMoKhoa_Click" />
                <asp:Button ID="btnXoa" runat="server" Text="Xóa tài khoản" CssClass="hs-xacnhan" OnClick="btnXoa_Click" />
            </div>
        </dialog>

        <div id="tkToast" class="hs-toast" role="status" hidden></div>
    </div>

    <script>
        (function () {
            var ds = JSON.parse('<%= System.Web.HttpUtility.JavaScriptStringEncode(Json) %>');
            var thongBao = '<%= System.Web.HttpUtility.JavaScriptStringEncode(ThongBao) %>';
            var $ = function (id) { return document.getElementById(id); };
            var hfMa = $('<%= hfMa.ClientID %>'), hfTab = $('<%= hfTab.ClientID %>'), hfTim = $('<%= hfTim.ClientID %>');
        var nut = { khoa: $('<%= btnKhoa.ClientID %>'), mo: $('<%= btnMoKhoa.ClientID %>'), xoa: $('<%= btnXoa.ClientID %>') };

            var TABS = [
                { k: 'all', ten: 'Tất cả', loc: function () { return true; } },
                { k: 'KhachHang', ten: 'Khách hàng', loc: function (a) { return !laAdmin(a); } },
                { k: 'Admin', ten: 'Admin', loc: laAdmin },
                { k: 'active', ten: 'Đang hoạt động', loc: function (a) { return a.TrangThai; } },
                { k: 'suspended', ten: 'Tạm ngưng', loc: function (a) { return !a.TrangThai; } }
            ];
            var KPI = [
                { k: 'all', ten: 'Tổng tài khoản', mau: 'xam', icon: '☰' },
                { k: 'active', ten: 'Đang hoạt động', mau: 'xanhla', icon: '✓' },
                { k: 'suspended', ten: 'Tạm ngưng', mau: 'do', icon: '!' },
                { k: 'Admin', ten: 'Quản trị viên (Admin)', mau: 'xanh', icon: '★' }
            ];
            var MOI_TRANG = 10, trang = 0;   // 0 = mở trang chứa tài khoản đang chọn
            var MAU_DON = { 'Chờ xác nhận': 'c0', 'Đã xác nhận': '', 'Đã hoàn thành': 'c2', 'Đã hủy': 'c3', 'Đã từ chối': 'c3' };

            // Mọi dữ liệu do người dùng nhập phải qua esc() trước khi đưa vào innerHTML
            function esc(s) {
                return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
                    return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
                });
            }
            function laAdmin(a) { return String(a.VaiTro).toLowerCase() === 'admin'; }
            function tien(n) { return Number(n).toLocaleString('vi-VN') + ' đ'; }
            function tab() { return TABS.filter(function (t) { return t.k === hfTab.value; })[0] || TABS[0]; }
            function dem(k) { return ds.filter(TABS.filter(function (t) { return t.k === k; })[0].loc).length; }
            function mauAvatar(a) { return !a.TrangThai ? 'do' : laAdmin(a) ? 'tim' : 'xanh'; }
            function chuCai(ten) {
                var p = String(ten || '?').trim().split(/\s+/);
                return (p.length < 2 ? p[0].slice(0, 2) : p[p.length - 2][0] + p[p.length - 1][0]).toUpperCase();
            }
            function danhSachLoc() {
                var tu = $('tkTim').value.trim().toLowerCase();
                return ds.filter(tab().loc).filter(function (a) {
                    return !tu || [a.HoTen, a.TenDangNhap, a.Email, a.SoDienThoai].some(function (v) {
                        return String(v || '').toLowerCase().indexOf(tu) >= 0;
                    });
                });
            }
            function nhanVaiTro(a) {
                return '<span class="tk-nhan ' + (laAdmin(a) ? 'tim' : 'xam') + '">' + (laAdmin(a) ? 'Admin' : 'Khách hàng') + '</span>';
            }

            function ve() {
                var dangTab = tab().k, loc = danhSachLoc();
                var tongTrang = Math.max(1, Math.ceil(loc.length / MOI_TRANG));
                var viTri = loc.map(function (a) { return String(a.MaNguoiDung); }).indexOf(hfMa.value);
                if (!trang) trang = viTri < 0 ? 1 : Math.floor(viTri / MOI_TRANG) + 1;
                trang = Math.min(trang, tongTrang);
                var trongTrang = loc.slice((trang - 1) * MOI_TRANG, trang * MOI_TRANG);
                var chon = trongTrang.filter(function (a) { return String(a.MaNguoiDung) === hfMa.value; })[0] || trongTrang[0];
                if (chon) hfMa.value = chon.MaNguoiDung;

                var nutTrang = '';
                function lienKet(so, chu) {
                    return '<a href="#" data-trang="' + so + '"' + (so === trang && chu === so ? ' class="active"' : '') + '>' + chu + '</a>';
                }
                if (tongTrang > 1) {
                    if (trang > 1) nutTrang += lienKet(trang - 1, '‹ Trước');
                    for (var i = 1; i <= tongTrang; i++) nutTrang += lienKet(i, i);
                    if (trang < tongTrang) nutTrang += lienKet(trang + 1, 'Sau ›');
                }
                $('tkTrang').innerHTML = nutTrang;
                $('tkTrang').hidden = !nutTrang;

                $('tkKpi').innerHTML = KPI.map(function (c) {
                    return '<button type="button" data-tab="' + c.k + '" class="tk-the ' + c.mau + (dangTab === c.k ? ' on' : '') + '">'
                        + '<span><span class="tk-nhanthe">' + c.ten + '</span><b>' + dem(c.k) + '</b></span>'
                        + '<i aria-hidden="true">' + c.icon + '</i></button>';
                }).join('');

                $('tkTabs').innerHTML = TABS.map(function (t) {
                    return '<button type="button" data-tab="' + t.k + '" class="' + (dangTab === t.k ? 'on' : '') + '">'
                        + t.ten + ' <b>' + dem(t.k) + '</b></button>';
                }).join('');

                $('tkTom').textContent = 'Hiển thị ' + loc.length + ' / ' + ds.length + ' tài khoản';
                $('tkDem').textContent = loc.length;

                $('tkDs').innerHTML = trongTrang.length ? trongTrang.map(function (a) {
                    return '<button type="button" data-ma="' + a.MaNguoiDung + '" class="tk-muc' + (a === chon ? ' on' : '') + '">'
                        + '<span class="tk-avatar ' + mauAvatar(a) + '">' + esc(chuCai(a.HoTen)) + '</span>'
                        + '<span class="tk-giua"><span class="tk-ten">' + esc(a.HoTen) + '</span>'
                        + '<span class="tk-phu">@' + esc(a.TenDangNhap) + ' ' + nhanVaiTro(a) + '</span></span>'
                        + '<span class="tk-cham ' + (a.TrangThai ? 'xanhla' : 'do') + '" title="' + (a.TrangThai ? 'Đang hoạt động' : 'Tạm ngưng') + '"></span>'
                        + '</button>';
                }).join('') : '<div class="tk-rong">Không tìm thấy tài khoản phù hợp.<br /><button type="button" data-xoaloc="1">Xóa bộ lọc</button></div>';

                $('tkChiTiet').innerHTML = chon ? chiTiet(chon) : '<div class="tk-rong">Không có tài khoản để hiển thị.</div>';
            }

            function chiTiet(a) {
                var nutThaoTac = a.DuocKhoa
                    ? '<button type="button" class="tk-nut ' + (a.TrangThai ? 'khoa' : 'mo') + '" data-hoi="' + (a.TrangThai ? 'khoa' : 'mo') + '">'
                    + (a.TrangThai ? 'Khóa tài khoản' : 'Mở khóa tài khoản') + '</button>'
                    + '<button type="button" class="tk-nut xoa" data-hoi="xoa"' + (a.DuocXoa ? '' : ' disabled title="Tài khoản đã có đơn đặt phòng, chỉ có thể khóa"') + '>Xóa</button>'
                    : '<span class="tk-ghichu">Tài khoản quản trị chỉ được xem</span>';

                var bang = a.Don.length
                    ? '<table><tr><th>Mã đơn</th><th>Homestay</th><th>Nhận - Trả phòng</th><th>Tổng tiền</th><th>Trạng thái</th></tr>'
                    + a.Don.map(function (d) {
                        return '<tr><td><a href="DonDatPhong.aspx?ma=' + d.Ma + '">#' + d.Ma + '</a></td><td>' + esc(d.Homestay) + '</td>'
                            + '<td>' + d.Nhan + ' → ' + d.Tra + '</td><td>' + tien(d.TongTien) + '</td>'
                            + '<td><span class="tag ' + (MAU_DON[d.TrangThai] || '') + '">' + esc(d.TrangThai) + '</span></td></tr>';
                    }).join('') + '</table>'
                    : '<div class="tk-rong">Tài khoản này chưa có lịch sử đặt phòng.</div>';

                function o(nhan, giaTri) {
                    return '<div><span>' + nhan + '</span><b>' + esc(giaTri || 'Chưa cập nhật') + '</b></div>';
                }

                return '<div class="tk-hoso">'
                    + '<span class="tk-avatar lon ' + mauAvatar(a) + '">' + esc(chuCai(a.HoTen)) + '</span>'
                    + '<div class="tk-giua"><h2>' + esc(a.HoTen) + '</h2>'
                    + '<p>@' + esc(a.TenDangNhap) + ' · Tham gia ngày ' + a.NgayTao + '</p>'
                    + nhanVaiTro(a) + ' <span class="tk-nhan ' + (a.TrangThai ? 'xanhla' : 'do') + '">● ' + (a.TrangThai ? 'Đang hoạt động' : 'Tạm ngưng') + '</span></div>'
                    + '<div class="tk-thaotac">' + nutThaoTac + '</div></div>'
                    + '<div class="tk-than">'
                    + '<div class="tk-so"><div><span>Số đơn đặt phòng</span><b>' + a.Don.length + ' <small>đơn</small></b></div>'
                    + '<div><span>Đã thanh toán</span><b class="xanh">' + tien(a.DaThanhToan) + '</b></div>'
                    + '<div><span>Số đơn đã hủy</span><b class="' + (a.SoDonHuy ? 'do' : '') + '">' + a.SoDonHuy + ' <small>đơn</small></b></div></div>'
                    + '<h3>Thông tin liên hệ</h3>'
                    + '<div class="tk-lienhe">' + o('Địa chỉ Email', a.Email) + o('Số điện thoại', a.SoDienThoai)
                    + o('Địa chỉ', a.DiaChi) + o('Ngày tạo tài khoản', a.NgayTao) + '</div>'
                    + '<h3>Lịch sử đặt phòng <small>' + a.Don.length + ' bản ghi</small></h3>'
                    + '<div class="tk-bang">' + bang + '</div></div>';
            }

            function hoi(loai) {
                var a = ds.filter(function (x) { return String(x.MaNguoiDung) === hfMa.value; })[0];
                if (!a) return;
                var chu = {
                    khoa: ['Khóa tài khoản?', ' sẽ không đăng nhập được cho đến khi được mở khóa. Đơn đặt phòng vẫn giữ nguyên.'],
                    mo: ['Mở khóa tài khoản?', ' sẽ đăng nhập lại được.'],
                    xoa: ['Xóa tài khoản?', ' sẽ bị xóa vĩnh viễn, không khôi phục được.']
                }[loai];
                $('tkHoiTieuDe').textContent = chu[0];
                $('tkHoiNoiDung').textContent = 'Tài khoản ' + a.HoTen + ' (@' + a.TenDangNhap + ')' + chu[1];
                for (var k in nut) nut[k].hidden = k !== loai;
                $('tkHoi').showModal();
            }

            document.querySelector('.tk').addEventListener('click', function (e) {
                var b = e.target.closest('button[data-tab], button[data-ma], button[data-hoi], button[data-xoaloc], a[data-trang]');
                if (!b) return;
                if (b.dataset.trang) { e.preventDefault(); trang = Number(b.dataset.trang); hfMa.value = ''; ve(); $('tkDs').scrollTop = 0; return; }
                if (b.dataset.hoi) return hoi(b.dataset.hoi);
                if (b.dataset.tab) { hfTab.value = b.dataset.tab; trang = 1; }
                if (b.dataset.ma) hfMa.value = b.dataset.ma;
                if (b.dataset.xoaloc) { hfTab.value = 'all'; $('tkTim').value = hfTim.value = ''; trang = 1; }
                var cuon = $('tkDs').scrollTop;
                ve();
                $('tkDs').scrollTop = cuon;
            });

            $('tkTim').value = hfTim.value;
            $('tkTim').addEventListener('input', function () { hfTim.value = this.value; trang = 1; ve(); });
            // Nhấn Enter trong ô tìm không được gửi form
            $('tkTim').addEventListener('keydown', function (e) { if (e.key === 'Enter') e.preventDefault(); });

            ve();

            if (thongBao) {
                $('tkToast').textContent = thongBao;
                $('tkToast').hidden = false;
                setTimeout(function () { $('tkToast').hidden = true; }, 3500);
            }
        })();
    </script>
</asp:Content>
