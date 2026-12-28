
<%@ Page Title="Doanh thu" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="DoanhThu.aspx.cs" Inherits="Presentation.Admin.DoanhThu" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .khung {
            position: relative;
            height: 290px;
        }

        .thanh {
            height: 8px;
            background: #eaf4fb;
            border-radius: 9px;
            margin: 4px 0 12px;
            overflow: hidden;
        }

        .thanh i {
            display: block;
            height: 100%;
            background: #1f6f9f;
            border-radius: 9px;
        }

        .dong {
            display: flex;
            justify-content: space-between;
            gap: 12px;
            padding: 9px 0;
            border-bottom: 1px solid #edf1f5;
        }

        /* Lớp phủ phiếu thanh toán */
        .receipt-dialog {
            display: none;
            position: fixed;
            inset: 0;
            z-index: 99999;
            width: 100%;
            height: 100%;
            padding: 25px 15px;
            overflow-y: auto;
            box-sizing: border-box;
            background: rgba(15, 35, 50, 0.65);
        }

        .receipt-card {
            width: 100%;
            max-width: 680px;
            margin: 25px auto;
            padding: 32px;
            box-sizing: border-box;
            background: #fff;
            border-radius: 18px;
            box-shadow: 0 15px 50px rgba(0,0,0,.2);
            color: #243746;
        }

        .receipt-header {
            text-align: center;
            padding-bottom: 20px;
            margin-bottom: 20px;
            border-bottom: 2px dashed #d8e4ec;
        }

        .receipt-header h2 {
            margin: 0 0 8px;
            color: #17658d;
            font-size: 25px;
        }

        .receipt-header p {
            margin: 5px 0;
            color: #718096;
        }

        .receipt-card h3 {
            text-align: center;
            color: #17658d;
            margin-bottom: 20px;
        }

        .receipt-card .dong span {
            color: #718096;
        }

        .receipt-card .dong b {
            text-align: right;
            color: #243746;
        }

        .receipt-total {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-top: 20px;
            padding: 18px;
            background: #edf7fc;
            border-radius: 12px;
            color: #17658d;
            font-size: 18px;
            font-weight: bold;
        }

        .receipt-footer {
            margin-top: 25px;
            text-align: center;
            color: #718096;
            font-style: italic;
        }

        .receipt-actions {
            display: flex;
            justify-content: center;
            gap: 12px;
            margin-top: 25px;
        }

        .receipt-actions button {
            padding: 10px 22px;
            border: none;
            border-radius: 8px;
            cursor: pointer;
        }

        .receipt-actions .btn-in {
            background: #17658d;
            color: white;
        }

        .receipt-actions .btn-dong {
            background: #e8edf1;
            color: #334155;
        }

        @media print {
            body * {
                visibility: hidden !important;
            }

            #phieu, #phieu * {
                visibility: visible !important;
            }

            #phieu {
                display: block !important;
                position: absolute !important;
                inset: 0 !important;
                width: 100% !important;
                height: auto !important;
                padding: 0 !important;
                margin: 0 !important;
                overflow: visible !important;
                background: white !important;
            }

            .receipt-card {
                max-width: 100% !important;
                margin: 0 !important;
                box-shadow: none !important;
                border-radius: 0 !important;
            }

            .receipt-actions {
                display: none !important;
            }
        }
    </style>

    <!-- THỐNG KÊ DOANH THU -->
    <div class="grid">

        <div class="box kpi">
            Tổng doanh thu (tất cả)
            <b class="n" id="kTong"></b>
        </div>

        <div class="box kpi">
            Doanh thu kỳ lọc
            <b class="n" id="kKy"></b>
        </div>

        <div class="box kpi">
            Số đơn có thu tiền
            <b class="n" id="kSo"></b>
        </div>

        <div class="box kpi">
            Thu trung bình mỗi đơn
            <b class="n" id="kTb"></b>
        </div>

    </div>

    <!-- BỘ LỌC -->
    <div class="box row">

        Từ ngày
        <input type="date" id="tu" />

        đến
        <input type="date" id="den" />

        <button type="button" data-n="7">7 ngày</button>
        <button type="button" data-n="30">30 ngày</button>
        <button type="button" data-n="6t">6 tháng</button>
        <button type="button" data-n="all">Tất cả</button>

        <button type="button" class="pri" id="xuat">
            Xuất CSV
        </button>

    </div>

    <!-- BIỂU ĐỒ -->
    <div class="box">

        <h3>Doanh thu và số đơn</h3>

        <div class="khung">
            <canvas id="bd"></canvas>
        </div>

    </div>

    <!-- CƠ CẤU VÀ TOP HOMESTAY -->
    <div class="grid">

        <div class="box">
            <h3>Cơ cấu thanh toán</h3>
            <div id="coCau"></div>
        </div>

        <div class="box">
            <h3>Top homestay theo doanh thu</h3>
            <div id="top"></div>
        </div>

    </div>

    <!-- DANH SÁCH DOANH THU -->
    <div class="box tb">

        <h3>Các khoản đã thu</h3>

        <table>

            <thead>
                <tr>
                    <th>Mã</th>
                    <th>Khách hàng</th>
                    <th>Homestay</th>
                    <th>Ngày thanh toán</th>
                    <th>Phương thức</th>
                    <th>Tổng tiền</th>
                    <th>Trạng thái</th>
                    <th>Phiếu</th>
                </tr>
            </thead>

            <tbody id="bang"></tbody>

        </table>

        <nav class="pager-bar" id="trang"></nav>

    </div>

    <!-- PHIẾU THANH TOÁN -->
    <div id="phieu"
         class="receipt-dialog"
         role="dialog"
         aria-modal="true"
         aria-labelledby="tieuDePhieu"
         style="display:none;">

        <div class="receipt-card">

            <div class="receipt-header">

                <h2>VŨNG TÀU STAY</h2>

                <p>HỆ THỐNG ĐẶT PHÒNG HOMESTAY</p>

                <p>PHIẾU XÁC NHẬN THANH TOÁN</p>

            </div>

            <h3 id="tieuDePhieu">PHIẾU THANH TOÁN</h3>

            <!-- Nội dung phiếu được JavaScript đưa vào đây -->
            <div id="noiDung"></div>

            <div class="receipt-total">
                <span>TỔNG THANH TOÁN</span>
                <strong id="tongPhieu">0 ₫</strong>
            </div>

            <div class="receipt-footer">
                Cảm ơn quý khách đã sử dụng dịch vụ của VungTau Stay!
            </div>

            <div class="receipt-actions">

                <button type="button"
                        class="btn-in"
                        onclick="inPhieu()">
                    In phiếu
                </button>

                <button type="button"
                        class="btn-dong"
                        onclick="dongPhieu()">
                    Đóng
                </button>

            </div>

        </div>

    </div>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/4.4.1/chart.umd.min.js"></script>

    <script>

var tatCa = JSON.parse('<%= System.Web.HttpUtility.JavaScriptStringEncode(Json ?? "[]") %>');

        var loc = [];
        var trang = 1;
        var bieuDo = null;

        var $ = function (id) {
            return document.getElementById(id);
        };

        // Định dạng tiền
        function tien(v) {
            return Math.round(Number(v) || 0).toLocaleString('vi-VN') + ' ₫';
        }

        // Chống chèn HTML
        function ma(s) {
            return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
                return '&#' + c.charCodeAt(0) + ';';
            });
        }

        // Định dạng ngày
        function vn(s) {
            if (!s) return '';

            var ngay = String(s).substring(0, 10);

            if (ngay.indexOf('-') < 0) return ngay;

            return ngay.split('-').reverse().join('/');
        }

        function iso(d) {
            return new Date(
                d - d.getTimezoneOffset() * 60000
            ).toISOString().slice(0, 10);
        }

        function tong(ds) {
            return ds.reduce(function (s, d) {
                return s + (Number(d.tien) || 0);
            }, 0);
        }

        function nhom(ds, khoa) {
            return ds.reduce(function (m, d) {
                var k = khoa(d);

                (m[k] = m[k] || []).push(d);

                return m;
            }, {});
        }

        function thanh(ten, v, max) {

            var phanTram = max ? v * 100 / max : 0;

            return '<div class="dong">' +
                '<span>' + ma(ten) + '</span>' +
                '<b>' + tien(v) + '</b>' +
                '</div>' +
                '<div class="thanh">' +
                '<i style="width:' + phanTram + '%"></i>' +
                '</div>';
        }

        // VẼ BIỂU ĐỒ
        function veBieuDo() {

            var tu = $('tu').value;
            var den = $('den').value;

            if (!den) return;

            var ngayDau = tu || (loc.length ? loc[loc.length - 1].ngay : den);

            var dau = new Date(ngayDau + 'T00:00:00');
            var cuoi = new Date(den + 'T00:00:00');

            if (isNaN(dau.getTime()) || isNaN(cuoi.getTime())) return;

            var theoThang = (cuoi - dau) / 86400000 > 31;
            var dai = theoThang ? 7 : 10;

            var g = nhom(loc, function (d) {
                return String(d.ngay).slice(0, dai);
            });

            var khoa = [];

            if (theoThang) {
                dau.setDate(1);
            }

            while (dau <= cuoi) {

                khoa.push(iso(dau).slice(0, dai));

                if (theoThang) {
                    dau.setMonth(dau.getMonth() + 1);
                }
                else {
                    dau.setDate(dau.getDate() + 1);
                }
            }

            if (bieuDo) {
                bieuDo.destroy();
            }

            bieuDo = new Chart($('bd'), {

                data: {

                    labels: khoa.map(function (k) {
                        return theoThang ? vn(k) : vn(k).slice(0, 5);
                    }),

                    datasets: [

                        {
                            type: 'line',
                            label: 'Số đơn',
                            yAxisID: 'don',
                            borderColor: '#f59e0b',

                            data: khoa.map(function (k) {
                                return Object.keys(
                                    nhom(g[k] || [], function (d) {
                                        return d.ma;
                                    })
                                ).length;
                            })
                        },

                        {
                            type: 'bar',
                            label: 'Doanh thu (triệu đ)',
                            backgroundColor: '#93c5fd',
                            borderRadius: 8,

                            data: khoa.map(function (k) {
                                return tong(g[k] || []) / 1000000;
                            })
                        }

                    ]

                },

                options: {

                    responsive: true,
                    maintainAspectRatio: false,

                    interaction: {
                        mode: 'index',
                        intersect: false
                    },

                    scales: {

                        y: {
                            beginAtZero: true
                        },

                        don: {
                            position: 'right',
                            beginAtZero: true,
                            grid: {
                                display: false
                            },
                            ticks: {
                                precision: 0
                            }
                        }

                    }

                }

            });

        }

        // HIỂN THỊ BẢNG
        function veBang() {

            var soTrang = Math.ceil(loc.length / 10);

            $('bang').innerHTML = loc.slice(
                (trang - 1) * 10,
                trang * 10
            ).map(function (d) {

                return '<tr>' +

                    '<td>#' + ma(d.ma) +
                    ' <small>' + ma(d.loai) + '</small></td>' +

                    '<td>' + ma(d.khach) + '</td>' +

                    '<td>' + ma(d.nha) + '</td>' +

                    '<td>' + vn(d.ngay) + '</td>' +

                    '<td>' + ma(d.pt) + '</td>' +

                    '<td><b>' + tien(d.tien) + '</b></td>' +

                    '<td><span class="tag">' + ma(d.tt) + '</span></td>' +

                    '<td>' +
                    '<button type="button" class="nut nut-xem" data-id="' +
                    ma(d.id) + '">' +
                    'Phiếu</button>' +
                    '</td>' +

                    '</tr>';

            }).join('') ||

                '<tr><td colspan="8">Không có đơn đã thanh toán trong khoảng này.</td></tr>';

            var h = '';

            for (var i = 1; soTrang > 1 && i <= soTrang; i++) {

                h += '<a href="#" data-t="' + i + '"' +
                    (i === trang ? ' class="active"' : '') +
                    '>' + i + '</a>';

            }

            $('trang').innerHTML = h;

            $('trang').style.display = h ? '' : 'none';

        }

        // CẬP NHẬT THỐNG KÊ
        function capNhat() {

            var tu = $('tu').value;
            var den = $('den').value;

            loc = tatCa.filter(function (d) {

                return (!tu || d.ngay >= tu) &&
                    (!den || d.ngay <= den);

            });

            trang = 1;

            $('kTong').textContent = tien(tong(tatCa));

            $('kKy').textContent = tien(tong(loc));

            var soDon = Object.keys(
                nhom(loc, function (d) {
                    return d.ma;
                })
            ).length;

            $('kSo').textContent = soDon;

            $('kTb').textContent = tien(
                soDon ? tong(loc) / soDon : 0
            );

            var pt = nhom(loc, function (d) {
                return d.pt;
            });

            $('coCau').innerHTML = ['QR', 'COD'].map(function (p) {

                return thanh(
                    p,
                    tong(pt[p] || []),
                    tong(loc)
                );

            }).join('');

            var nha = nhom(loc, function (d) {
                return d.nha;
            });

            var top = Object.keys(nha).map(function (k) {

                return [k, tong(nha[k])];

            }).sort(function (a, b) {

                return b[1] - a[1];

            }).slice(0, 4);

            $('top').innerHTML = top.map(function (t) {

                return thanh(
                    t[0],
                    t[1],
                    top.length ? top[0][1] : 0
                );

            }).join('') || 'Chưa có dữ liệu.';

            veBang();

            veBieuDo();

        }

        // CHỌN KHOẢNG THỜI GIAN
        function chonKy(n) {

            var nay = new Date();
            var tu = new Date();

            if (n === '6t') {

                tu = new Date(
                    nay.getFullYear(),
                    nay.getMonth() - 5,
                    1
                );

            }
            else if (n !== 'all') {

                tu.setDate(tu.getDate() - (Number(n) - 1));

            }

            $('tu').value = n === 'all' ? '' : iso(tu);

            $('den').value = iso(nay);

            capNhat();

        }

        // NÚT LỌC NHANH
        document.querySelectorAll('[data-n]').forEach(function (b) {

            b.onclick = function () {
                chonKy(b.dataset.n);
            };

        });

        // LỌC NGÀY
        ['tu', 'den'].forEach(function (id) {

            $(id).onchange = function () {

                if (!$('den').value) {
                    $('den').value = iso(new Date());
                }

                capNhat();

            };

            $(id).onkeydown = function (e) {

                if (e.key === 'Enter') {
                    e.preventDefault();
                }

            };

        });

        // PHÂN TRANG
        $('trang').onclick = function (e) {

            var nut = e.target.closest('[data-t]');

            if (!nut) return;

            e.preventDefault();

            trang = Number(nut.dataset.t);

            veBang();

        };

        // MỞ PHIẾU THANH TOÁN
        $('bang').onclick = function (e) {

            // Lấy đúng nút Phiếu kể cả khi bấm vào phần tử con
            var nut = e.target.closest('.nut-xem');

            if (!nut) return;

            var id = nut.getAttribute('data-id');

            var d = loc.filter(function (x) {

                return String(x.id) === String(id);

            })[0];

            if (!d) {

                alert('Không tìm thấy thông tin phiếu thanh toán.');

                return;

            }

            // Nội dung phiếu
            var noiDung = [

                ['Mã đơn', '#' + d.ma],

                ['Khoản thu', d.loai],

                ['Khách hàng', d.khach],

                ['Số điện thoại', d.sdt || 'Chưa cập nhật'],

                ['Homestay', d.nha],

                ['Số đêm', d.dem || 0],

                ['Ngày thanh toán', vn(d.ngay)],

                ['Phương thức', d.pt],

                ['Mã giao dịch', d.gd || 'Không có'],

                ['Trạng thái', d.tt]

            ];

            $('noiDung').innerHTML = noiDung.map(function (r) {

                return '<div class="dong">' +

                    '<span>' + ma(r[0]) + '</span>' +

                    '<b>' + ma(r[1]) + '</b>' +

                    '</div>';

            }).join('');

            $('tongPhieu').textContent = tien(d.tien);

            // Hiển thị phiếu
            $('phieu').style.display = 'block';

            document.body.style.overflow = 'hidden';

        };

        // ĐÓNG PHIẾU
        function dongPhieu() {

            $('phieu').style.display = 'none';

            document.body.style.overflow = '';

        }

        // IN PHIẾU
        function inPhieu() {

            window.print();

        }

        // Bấm nền tối để đóng
        $('phieu').onclick = function (e) {

            if (e.target === $('phieu')) {
                dongPhieu();
            }

        };

        // Nhấn ESC để đóng
        document.addEventListener('keydown', function (e) {

            if (e.key === 'Escape') {
                dongPhieu();
            }

        });

        // XUẤT CSV
        $('xuat').onclick = function () {

            var dong = [

                [
                    'Mã',
                    'Khách hàng',
                    'Homestay',
                    'Ngày thanh toán',
                    'Phương thức',
                    'Số tiền',
                    'Trạng thái'
                ]

            ].concat(

                loc.map(function (d) {

                    return [
                        d.ma,
                        d.khach,
                        d.nha,
                        vn(d.ngay),
                        d.pt,
                        d.tien,
                        d.tt
                    ];

                })

            );

            var csv = dong.map(function (r) {

                return r.map(function (v) {

                    var s = String(v == null ? '' : v);

                    if (/^[=+\-@]/.test(s)) {
                        s = "'" + s;
                    }

                    return '"' + s.replace(/"/g, '""') + '"';

                }).join(',');

            }).join('\r\n');

            var a = document.createElement('a');

            a.href = URL.createObjectURL(
                new Blob(
                    ['\ufeff' + csv],
                    { type: 'text/csv;charset=utf-8' }
                )
            );

            a.download = 'doanh-thu.csv';

            a.click();

            URL.revokeObjectURL(a.href);

        };

        // KHỞI TẠO
        chonKy('6t');

    </script>

</asp:Content>
