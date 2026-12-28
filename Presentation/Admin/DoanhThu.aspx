<%@ Page Title="Doanh thu" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="DoanhThu.aspx.cs" Inherits="Presentation.Admin.DoanhThu" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .khung { position: relative; height: 290px }
        .thanh { height: 8px; background: #eaf4fb; border-radius: 9px; margin: 4px 0 12px }
        .thanh i { display: block; height: 100%; background: #1f6f9f; border-radius: 9px }
        .dong { display: flex; justify-content: space-between; gap: 8px }
        @media print { body * { visibility: hidden } #phieu, #phieu * { visibility: visible } #phieu button { display: none } }
    </style>

    <div class="grid">
        <div class="box kpi">Tổng doanh thu (tất cả)<b class="n" id="kTong"></b></div>
        <div class="box kpi">Doanh thu kỳ lọc<b class="n" id="kKy"></b></div>
        <div class="box kpi">Số đơn có thu tiền<b class="n" id="kSo"></b></div>
        <div class="box kpi">Thu trung bình mỗi đơn<b class="n" id="kTb"></b></div>
    </div>

    <div class="box row">
        Từ ngày <input type="date" id="tu" /> đến <input type="date" id="den" />
        <button type="button" data-n="7">7 ngày</button>
        <button type="button" data-n="30">30 ngày</button>
        <button type="button" data-n="6t">6 tháng</button>
        <button type="button" data-n="all">Tất cả</button>
        <button type="button" class="pri" id="xuat">Xuất CSV</button>
    </div>

    <div class="box"><h3>Doanh thu và số đơn</h3><div class="khung"><canvas id="bd"></canvas></div></div>

    <div class="grid">
        <div class="box"><h3>Cơ cấu thanh toán</h3><div id="coCau"></div></div>
        <div class="box"><h3>Top homestay theo doanh thu</h3><div id="top"></div></div>
    </div>

    <div class="box tb">
        <h3>Các khoản đã thu</h3>
        <table>
            <thead><tr><th>Mã</th><th>Khách hàng</th><th>Homestay</th><th>Ngày thanh toán</th><th>Phương thức</th><th>Tổng tiền</th><th>Trạng thái</th><th></th></tr></thead>
            <tbody id="bang"></tbody>
        </table>
        <nav class="pager-bar" id="trang"></nav>
    </div>

    <dialog id="phieu">
        <h3>Phiếu thanh toán</h3>
        <div id="noiDung"></div>
        <p><button type="button" class="pri" onclick="window.print()">In phiếu</button>
           <button type="button" onclick="document.getElementById('phieu').close()">Đóng</button></p>
    </dialog>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/4.4.1/chart.umd.min.js"></script>
    <script>
        var tatCa = <%= Json %>, loc = [], trang = 1, bieuDo;
        var $ = function (id) { return document.getElementById(id); };
        function tien(v) { return Math.round(v).toLocaleString('vi-VN') + ' ₫'; }
        function ma(s) { return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) { return '&#' + c.charCodeAt(0) + ';'; }); }
        function vn(s) { return s.split('-').reverse().join('/'); }
        function iso(d) { return new Date(d - d.getTimezoneOffset() * 60000).toISOString().slice(0, 10); }
        function tong(ds) { return ds.reduce(function (s, d) { return s + d.tien; }, 0); }
        function nhom(ds, khoa) {
            return ds.reduce(function (m, d) { var k = khoa(d); (m[k] = m[k] || []).push(d); return m; }, {});
        }
        function thanh(ten, v, max) {
            return '<div class="dong"><span>' + ma(ten) + '</span><b>' + tien(v) + '</b></div><div class="thanh"><i style="width:' + (max ? v * 100 / max : 0) + '%"></i></div>';
        }

        function veBieuDo() {
            var tu = $('tu').value, den = $('den').value;
            var dau = new Date((tu || (loc.length ? loc[loc.length - 1].ngay : den)) + 'T00:00');
            var cuoi = new Date(den + 'T00:00');
            var theoThang = (cuoi - dau) / 86400000 > 31;
            var dai = theoThang ? 7 : 10;
            var g = nhom(loc, function (d) { return d.ngay.slice(0, dai); });
            var khoa = [];
            if (theoThang) dau.setDate(1);
            while (dau <= cuoi) {
                khoa.push(iso(dau).slice(0, dai));
                if (theoThang) dau.setMonth(dau.getMonth() + 1); else dau.setDate(dau.getDate() + 1);
            }
            if (bieuDo) bieuDo.destroy();
            bieuDo = new Chart($('bd'), {
                data: {
                    labels: khoa.map(function (k) { return theoThang ? vn(k) : vn(k).slice(0, 5); }),
                    datasets: [
                        { type: 'line', label: 'Số đơn', yAxisID: 'don', borderColor: '#f59e0b', data: khoa.map(function (k) { return Object.keys(nhom(g[k] || [], function (d) { return d.ma; })).length; }) },
                        { type: 'bar', label: 'Doanh thu (triệu đ)', backgroundColor: '#93c5fd', borderRadius: 8, data: khoa.map(function (k) { return tong(g[k] || []) / 1000000; }) }
                    ]
                },
                options: {
                    maintainAspectRatio: false, interaction: { mode: 'index', intersect: false }, scales: {
                        y: { beginAtZero: true },
                        don: { position: 'right', beginAtZero: true, grid: { display: false }, ticks: { precision: 0 } }
                    }
                }
            });
        }

        function veBang() {
            var soTrang = Math.ceil(loc.length / 10);
            $('bang').innerHTML = loc.slice((trang - 1) * 10, trang * 10).map(function (d) {
                return '<tr><td>#' + d.ma + ' <small>' + ma(d.loai) + '</small></td><td>' + ma(d.khach) + '</td><td>' + ma(d.nha) + '</td><td>' + vn(d.ngay) + '</td><td>' + ma(d.pt) + '</td><td><b>' + tien(d.tien) + '</b></td><td><span class="tag">' + ma(d.tt) + '</span></td><td><button type="button" class="nut nut-xem" data-id="' + d.id + '">Phiếu</button></td></tr>';
            }).join('') || '<tr><td colspan="8">Không có đơn đã thanh toán trong khoảng này.</td></tr>';
            var h = '';
            for (var i = 1; soTrang > 1 && i <= soTrang; i++) h += '<a href="#" data-t="' + i + '"' + (i === trang ? ' class="active"' : '') + '>' + i + '</a>';
            $('trang').innerHTML = h;
            $('trang').style.display = h ? '' : 'none';
        }

        function capNhat() {
            var tu = $('tu').value, den = $('den').value;
            loc = tatCa.filter(function (d) { return (!tu || d.ngay >= tu) && d.ngay <= den; });
            trang = 1;
            $('kTong').textContent = tien(tong(tatCa));
            $('kKy').textContent = tien(tong(loc));
            var soDon = Object.keys(nhom(loc, function (d) { return d.ma; })).length;
            $('kSo').textContent = soDon;
            $('kTb').textContent = tien(soDon ? tong(loc) / soDon : 0);
            var pt = nhom(loc, function (d) { return d.pt; });
            $('coCau').innerHTML = ['QR', 'COD'].map(function (p) { return thanh(p, tong(pt[p] || []), tong(loc)); }).join('');
            var nha = nhom(loc, function (d) { return d.nha; });
            var top = Object.keys(nha).map(function (k) { return [k, tong(nha[k])]; })
                .sort(function (a, b) { return b[1] - a[1]; }).slice(0, 4);
            $('top').innerHTML = top.map(function (t) { return thanh(t[0], t[1], top[0][1]); }).join('') || 'Chưa có dữ liệu.';
            veBang();
            veBieuDo();
        }

        function chonKy(n) {
            var nay = new Date(), tu = new Date();
            if (n === '6t') tu = new Date(nay.getFullYear(), nay.getMonth() - 5, 1);
            else if (n !== 'all') tu.setDate(tu.getDate() - (n - 1));
            $('tu').value = n === 'all' ? '' : iso(tu);
            $('den').value = iso(nay);
            capNhat();
        }

        document.querySelectorAll('[data-n]').forEach(function (b) { b.onclick = function () { chonKy(b.dataset.n); }; });
        ['tu', 'den'].forEach(function (id) {
            $(id).onchange = function () { if (!$('den').value) $('den').value = iso(new Date()); capNhat(); };
            $(id).onkeydown = function (e) { if (e.key === 'Enter') e.preventDefault(); };
        });
        $('trang').onclick = function (e) {
            if (!e.target.dataset.t) return;
            e.preventDefault();
            trang = +e.target.dataset.t;
            veBang();
        };
        $('bang').onclick = function (e) {
            var d = loc.filter(function (x) { return x.id === e.target.dataset.id; })[0];
            if (!d) return;
            $('noiDung').innerHTML = [['Mã đơn', '#' + d.ma], ['Khoản thu', d.loai], ['Khách hàng', d.khach], ['Số điện thoại', d.sdt], ['Homestay', d.nha], ['Số đêm', d.dem],
            ['Ngày thanh toán', vn(d.ngay)], ['Phương thức', d.pt], ['Mã giao dịch', d.gd || 'Không có'], ['Số tiền', tien(d.tien)]]
                .map(function (r) { return '<div class="dong"><span>' + r[0] + '</span><b>' + ma(r[1]) + '</b></div>'; }).join('');
            $('phieu').showModal();
        };
        $('xuat').onclick = function () {
            var dong = [['Mã', 'Khách hàng', 'Homestay', 'Ngày thanh toán', 'Phương thức', 'Số tiền', 'Trạng thái']]
                .concat(loc.map(function (d) { return [d.ma, d.khach, d.nha, vn(d.ngay), d.pt, d.tien, d.tt]; }));
            var csv = dong.map(function (r) {
                return r.map(function (v) {
                    var s = String(v);
                    if (/^[=+\-@]/.test(s)) s = "'" + s; // chặn công thức khi mở bằng Excel
                    return '"' + s.replace(/"/g, '""') + '"';
                }).join(',');
            }).join('\r\n');
            var a = document.createElement('a');
            a.href = URL.createObjectURL(new Blob(['\ufeff' + csv], { type: 'text/csv;charset=utf-8' }));
            a.download = 'doanh-thu.csv';
            a.click();
        };
        chonKy('6t');
    </script>
</asp:Content>
