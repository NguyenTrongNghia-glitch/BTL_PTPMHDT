<%@ Page Title="Đơn đặt phòng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="DonDatPhong.aspx.cs" Inherits="Presentation.Admin.DonDatPhong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:HiddenField ID="hfMa" runat="server" />
    <asp:HiddenField ID="hfMo" runat="server" />
    <asp:HiddenField ID="hfViec" runat="server" />
    <asp:HiddenField ID="hfTab" runat="server" />
    <asp:HiddenField ID="hfTim" runat="server" />
    <asp:HiddenField ID="hfTu" runat="server" />
    <asp:HiddenField ID="hfDen" runat="server" />
    <asp:HiddenField ID="hfTrang" runat="server" />
    <asp:Button ID="btnThucHien" runat="server" Style="display: none" OnClick="btnThucHien_Click" />

    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap" />
    <div class="tk dh">
        <div id="dhCongCu" class="dh-congcu">
            <div id="dhKieu" class="dh-kieu" aria-label="Kiểu xem chi tiết">
                <button type="button" data-kieu="drawer">Drawer</button>
                <button type="button" data-kieu="modal">Modal</button>
                <button type="button" data-kieu="inline">Nhúng trang</button>
            </div>
            <button type="button" id="dhLamMoi" class="dh-lammoi">↻ Làm mới</button>
        </div>

        <div id="dhKpi" class="tk-kpi"></div>

        <div id="dhNhung" hidden></div>

        <div class="tk-khung">
            <div class="tk-tabs"><div id="dhTabs"></div></div>
            <div class="dh-loc">
                <span class="dh-otim"><svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="11" cy="11" r="7"/><path d="M21 21l-4.3-4.3"/></svg><input type="search" id="dhTim" placeholder="Mã đơn, tên khách, homestay..." aria-label="Tìm đơn" /></span>
                <label>Ngày đặt từ <input type="date" id="dhTu" /></label>
                <label>đến <input type="date" id="dhDen" /></label>
                <button type="button" data-xoaloc="1">Xóa lọc</button>
            </div>
            <div class="tb">
                <table>
                    <thead><tr><th>Mã</th><th>Khách hàng</th><th>Homestay</th><th>Ngày đặt</th><th>Tổng tiền</th><th>Thanh toán</th><th>Trạng thái</th><th class="dh-phai">Thao tác</th></tr></thead>
                    <tbody id="dhBang"></tbody>
                </table>
            </div>
            <div class="dh-chan"><span id="dhTom"></span><span>Mẹo: bấm <b>Xem</b> để mở thẻ chi tiết (đổi kiểu Drawer / Modal / Nhúng ở góc trên).</span></div>
        </div>

        <dialog id="dhNgan" class="dh-hop"></dialog>

        <div id="dhToast" class="hs-toast" role="status" hidden></div>
    </div>

    <script>
        (function () {
            var ds = JSON.parse('<%= System.Web.HttpUtility.JavaScriptStringEncode(Json) %>');
        var thongBao = '<%= System.Web.HttpUtility.JavaScriptStringEncode(ThongBao) %>';
        var $ = function (id) { return document.getElementById(id); };
        var hf = {
            ma: $('<%= hfMa.ClientID %>'), mo: $('<%= hfMo.ClientID %>'), viec: $('<%= hfViec.ClientID %>'),
            tab: $('<%= hfTab.ClientID %>'), tim: $('<%= hfTim.ClientID %>'), tu: $('<%= hfTu.ClientID %>'),
            den: $('<%= hfDen.ClientID %>'), trang: $('<%= hfTrang.ClientID %>')
        };
        var btnThucHien = $('<%= btnThucHien.ClientID %>');

            var TABS = [
                { k: 'all', ten: 'Tất cả', the: 'Tổng đơn', mau: 'xam', icon: 'lop' },
                { k: 'pending', ten: 'Chờ xác nhận', the: 'Chờ xác nhận', mau: 'vang', icon: 'dongho' },
                { k: 'cancel_req', ten: 'Yêu cầu hủy', the: 'Có yêu cầu hủy', mau: 'do', icon: 'canhbao' },
                { k: 'confirmed', ten: 'Đã xác nhận', the: 'Đã xác nhận', mau: 'xanh', icon: 'lich' },
                { k: 'completed', ten: 'Đã hoàn thành', the: 'Đã hoàn thành', mau: 'xanhla', icon: 'tich' },
                { k: 'closed', ten: 'Đã hủy / từ chối' }
            ];
            // Câu hỏi xác nhận và kiểu nút cho từng thao tác
            var VIEC = {
                TuChoi: ['Từ chối', 'do', 'Từ chối đơn này?'],
                Huy: ['Hủy đơn', 'do', 'Hủy đơn này?'],
                TuChoiHuy: ['Từ chối hủy', '', 'Từ chối yêu cầu hủy? Đơn được giữ nguyên.'],
                DuyetHuy: ['Duyệt hủy đơn', 'nguyhiem', 'Duyệt hủy đơn này? Tiền cọc (nếu có) được ghi là đã hoàn.'],
                KhongDen: ['Khách không đến', 'do', 'Đóng đơn vì khách không đến? Khách mất tiền cọc.'],
                XacNhan: ['Xác nhận đơn', 'pri', 'Đã nhận đủ tiền cọc của khách?'],
                CheckIn: ['Khách check-in, thu tiền', 'pri', 'Đã thu đủ tiền của khách?'],
                HoanThanh: ['Đánh dấu Hoàn thành', 'xanhla', 'Đánh dấu đơn hoàn thành?']
            };

            var ICON = {
                lop: '<path d="M12 3l9 5-9 5-9-5 9-5zM3 13l9 5 9-5"/>',
                dongho: '<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>',
                canhbao: '<path d="M12 4l9 16H3L12 4zM12 10v4M12 17v.5"/>',
                lich: '<path d="M4 6h16v15H4zM4 10h16M8 3v4M16 3v4M9 15l2 2 4-4"/>',
                tich: '<circle cx="12" cy="12" r="9"/><path d="M8 12l3 3 5-6"/>',
                mat: '<path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/>',
                co: '<path d="M5 21V4h13l-3 4 3 4H5"/>',
                cam: '<circle cx="12" cy="12" r="9"/><path d="M5.6 5.6l12.8 12.8"/>',
                dau: '<path d="M5 13l4 4L19 7"/>'
            };
            function icon(k) { return '<svg class="dh-ic" viewBox="0 0 24 24" aria-hidden="true">' + ICON[k] + '</svg>'; }

            var kieu = 'drawer';
            try { kieu = localStorage.getItem('dhKieu') || 'drawer'; } catch (e) { }

            // Mọi dữ liệu do người dùng nhập phải qua esc() trước khi đưa vào innerHTML
            function esc(s) {
                return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
                    return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
                });
            }
            function tien(n) { return Number(n).toLocaleString('vi-VN') + ' ₫'; }
            function tim(ma) { return ds.filter(function (d) { return String(d.Ma) === String(ma); })[0]; }
            function tab() { return TABS.filter(function (t) { return t.k === hf.tab.value; })[0] || TABS[0]; }
            // "Tất cả" không gồm đơn đã đóng, giống mẫu; xem đơn đóng ở tab riêng
            function thuocTab(d, k) { return k === 'all' ? d.Nhom !== 'closed' : d.Nhom === k; }
            function dem(k) { return ds.filter(function (d) { return thuocTab(d, k); }).length; }

            function danhSachLoc() {
                var tu = hf.tim.value.trim().toLowerCase().replace(/^#/, ''), k = tab().k;
                return ds.filter(function (d) {
                    return thuocTab(d, k)
                        && (!tu || String(d.Ma).indexOf(tu) >= 0
                            || String(d.Khach || '').toLowerCase().indexOf(tu) >= 0
                            || String(d.Homestay || '').toLowerCase().indexOf(tu) >= 0)
                        && (!hf.tu.value || d.NgayDatIso >= hf.tu.value)
                        && (!hf.den.value || d.NgayDatIso <= hf.den.value);
                });
            }

            function nhanTrangThai(d) {
                if (d.Nhom === 'cancel_req') return '<span class="dh-nhan do">● Có yêu cầu hủy</span>';
                var mau = { 'Chờ xác nhận': 'vang', 'Đã xác nhận': 'xanh', 'Đã hoàn thành': 'xanhla' }[d.TrangThai] || 'xam';
                return '<span class="dh-nhan ' + mau + '">● ' + esc(d.TrangThai) + '</span>';
            }
            function nhanThanhToan(d) {
                var mau = d.ThanhToan === 'Đã thanh toán' ? 'xanhla'
                    : d.ThanhToan === 'Chưa thanh toán' || d.ThanhToan === 'Đã hoàn tiền' ? 'xam' : 'vang';
                return '<span class="dh-nhan vien ' + mau + '">' + esc(d.ThanhToan) + '</span>';
            }
            function nutViec(d, viec, chu) {
                var hinh = { XacNhan: 'dau', HoanThanh: 'co', DuyetHuy: 'cam' }[viec];
                return '<button type="button" class="dh-nut ' + VIEC[viec][1] + '" data-viec="' + viec + '" data-ma="' + d.Ma + '">' + (hinh && !chu ? icon(hinh) : '') + (chu || VIEC[viec][0]) + '</button>';
            }

            function theChiTiet(d) {
                var thuTu = ['TuChoi', 'TuChoiHuy', 'DuyetHuy', 'KhongDen', 'XacNhan', 'CheckIn', 'HoanThanh'];
                var nut = thuTu.filter(function (v) { return d[v]; }).map(function (v) {
                    if (v === 'CheckIn') return nutViec(d, v, d.ThanhToan === 'Đã đặt cọc' ? 'Khách check-in, thu phần còn lại' : 'Khách check-in, thu đủ 100%');
                    return nutViec(d, v);
                }).join('');
                if (!nut && d.Nhom === 'completed') nut = '<span class="dh-xong">' + icon('tich') + 'Đơn hàng đã hoàn tất</span>';
                var coc = d.ThanhToan === 'Đã đặt cọc' && d.TienCoc != null
                    ? '<small>Đã cọc ' + tien(d.TienCoc) + ', còn lại ' + tien(d.TongTien - d.TienCoc) + '</small>' : '';

                return '<div class="dh-the">'
                    + '<div class="dh-dau"><div><small>ĐƠN ĐẶT PHÒNG</small><h3>#' + d.Ma + ' — ' + esc(d.Khach) + '</h3></div>'
                    + '<div class="dh-dauphai">' + nhanTrangThai(d) + '<button type="button" class="dh-dong" data-dong="1" title="Đóng">✕</button></div></div>'
                    + '<div class="dh-hai">'
                    + '<div><small>Chỗ nghỉ</small><b>' + esc(d.Homestay) + '</b><span>' + d.SoDem + ' đêm • ' + d.SoKhach + ' khách</span>'
                    + '<small>Nhận ' + d.Nhan + ' — Trả ' + d.Tra + '</small></div>'
                    + '<div><small>Thanh toán &amp; Liên hệ</small><b class="dh-tien">' + tien(d.TongTien) + '</b>'
                    + '<span>' + nhanThanhToan(d) + ' ' + esc(d.PhuongThuc || 'Chưa chọn phương thức') + '</span>' + coc
                    + '<small>' + esc(d.Sdt) + '</small></div></div>'
                    + (d.LyDoHuy && d.Nhom === 'cancel_req' ? '<p class="dh-lydo"><b>Lý do hủy:</b> ' + esc(d.LyDoHuy) + '</p>' : '')
                    + (d.GhiChu ? '<p class="dh-ghichu"><b>Ghi chú:</b> ' + esc(d.GhiChu) + '</p>' : '')
                    + (d.HuongDan ? '<p class="dh-ghichu">' + esc(d.HuongDan) + '</p>' : '')
                    + '<div class="dh-cuoi"><small>Ngày đặt: ' + d.NgayDat + ' · ' + esc(d.Email) + '</small><div>' + nut + '</div></div>'
                    + '</div>';
            }

            function ve() {
                var k = tab().k, loc = danhSachLoc();

                $('dhKpi').innerHTML = TABS.filter(function (t) { return t.the; }).map(function (t) {
                    return '<button type="button" data-tab="' + t.k + '" class="tk-the ' + t.mau + (k === t.k ? ' on' : '') + '">'
                        + '<span><span class="tk-nhanthe">' + t.the + '</span><b>' + dem(t.k) + '</b></span>'
                        + '<i aria-hidden="true">' + icon(t.icon) + '</i></button>';
                }).join('');

                $('dhTabs').innerHTML = TABS.map(function (t) {
                    return '<button type="button" data-tab="' + t.k + '" class="' + (k === t.k ? 'on' : '') + '">' + t.ten + ' <b class="' + (t.mau || 'xam') + '">' + dem(t.k) + '</b></button>';
                }).join('');

                $('dhBang').innerHTML = loc.length ? loc.map(function (d) {
                    return '<tr' + (hf.mo.value && String(d.Ma) === hf.ma.value ? ' class="on"' : '') + '>'
                        + '<td><b>#' + d.Ma + '</b></td><td>' + esc(d.Khach) + '</td><td>' + esc(d.Homestay) + '</td><td>' + d.NgayDat + '</td>'
                        + '<td><b>' + tien(d.TongTien) + '</b></td><td>' + nhanThanhToan(d) + '</td><td>' + nhanTrangThai(d) + '</td>'
                        + '<td class="dh-phai">'
                        + (d.XacNhan ? nutViec(d, 'XacNhan', 'Duyệt') : '')
                        + (d.DuyetHuy ? nutViec(d, 'DuyetHuy', 'Duyệt hủy') : '')
                        + '<button type="button" class="dh-nut xem" data-xem="' + d.Ma + '">' + icon('mat') + 'Xem</button></td></tr>';
                }).join('') : '<tr><td colspan="8" class="tk-rong">Không tìm thấy đơn đặt phòng phù hợp.</td></tr>';

                $('dhTom').textContent = 'Hiển thị ' + loc.length + ' đơn đặt phòng';

                Array.prototype.forEach.call(document.querySelectorAll('#dhKieu button'), function (b) {
                    b.className = b.dataset.kieu === kieu ? 'on' : '';
                });
                veChiTiet();
            }

            function veChiTiet() {
                var d = hf.mo.value ? tim(hf.ma.value) : null;
                var ngan = $('dhNgan'), nhung = $('dhNhung');
                nhung.hidden = !(d && kieu === 'inline');
                nhung.innerHTML = nhung.hidden ? '' : theChiTiet(d);

                if (d && kieu !== 'inline') {
                    ngan.className = 'dh-hop ' + kieu;
                    ngan.innerHTML = (kieu === 'drawer'
                        ? '<div class="dh-nganh"><span>Xem nhanh chi tiết (Drawer)</span><button type="button" data-dong="1" title="Đóng">✕</button></div>' : '')
                        + theChiTiet(d);
                    if (!ngan.open) ngan.showModal();
                } else {
                    ngan.innerHTML = '';
                    if (ngan.open) ngan.close();
                }
            }

            function dong() { hf.mo.value = ''; ve(); }

            function thucHien(viec, ma) {
                if (!confirm(VIEC[viec][2])) return;
                hf.viec.value = viec;
                hf.ma.value = ma;
                btnThucHien.click();
            }

            document.querySelector('.dh').addEventListener('click', function (e) {
                if (e.target === $('dhNgan')) return dong();   // bấm ra ngoài khung
                var b = e.target.closest('button');
                if (!b) return;
                var d = b.dataset;
                if (d.viec) return thucHien(d.viec, d.ma);
                if (d.dong) return dong();
                if (d.xem) { hf.ma.value = d.xem; hf.mo.value = '1'; }
                if (d.tab) hf.tab.value = d.tab;
                if (d.xoaloc) {
                    hf.tab.value = 'all';
                    $('dhTim').value = $('dhTu').value = $('dhDen').value = hf.tim.value = hf.tu.value = hf.den.value = '';
                }
                ve();
                if (d.xem && kieu === 'inline') $('dhNhung').scrollIntoView({ behavior: 'smooth', block: 'nearest' });
            });

            // Phím Esc đóng khung chi tiết
            $('dhNgan').addEventListener('cancel', function (e) { e.preventDefault(); dong(); });

            [['dhTim', hf.tim], ['dhTu', hf.tu], ['dhDen', hf.den]].forEach(function (cap) {
                var o = $(cap[0]);
                o.value = cap[1].value;
                o.addEventListener('input', function () { cap[1].value = o.value; ve(); });
                o.addEventListener('keydown', function (e) { if (e.key === 'Enter') e.preventDefault(); });
            });

            // Đưa công cụ lên thanh trên cùng và thêm số đếm vào menu trái, chỉ ở trang này
            var thanh = document.querySelector('.area > header'), congCu = $('dhCongCu');
            thanh.insertBefore(congCu, thanh.querySelector('.user'));
            $('dhKieu').addEventListener('click', function (e) {
                var k = e.target.dataset.kieu;
                if (!k) return;
                kieu = k;
                try { localStorage.setItem('dhKieu', kieu); } catch (err) { }
                if (k === 'inline' && !hf.mo.value && danhSachLoc()[0]) {
                    hf.ma.value = danhSachLoc()[0].Ma;
                    hf.mo.value = '1';
                }
                ve();
            });
            $('dhLamMoi').addEventListener('click', function () { location.href = location.pathname; });

            Array.prototype.forEach.call(document.querySelectorAll('.ad > aside > a'), function (link) {
                var k = /DonDatPhong/i.test(link.getAttribute('href')) ? 'all'
                    : /YeuCauHuy/i.test(link.getAttribute('href')) ? 'cancel_req' : '';
                if (!k) return;
                var so = document.createElement('em');
                so.className = 'dh-somenu' + (k === 'cancel_req' ? ' do' : '');
                so.textContent = dem(k);
                link.appendChild(so);
            });

            ve();

            if (thongBao) {
                $('dhToast').textContent = thongBao;
                $('dhToast').hidden = false;
                setTimeout(function () { $('dhToast').hidden = true; }, 3500);
            }
        })();
    </script>
</asp:Content>
