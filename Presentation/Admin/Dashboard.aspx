<%@ Page Title="Tổng quan hệ thống" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Presentation.Admin.Dashboard" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .mid.bd { grid-template-columns: 3fr 2fr }
        .khung { position: relative; height: 300px }
        @media(max-width:1100px) { .mid.bd { grid-template-columns: 1fr } }
    </style>
    <div class="grid">
        <div class="box kpi">Doanh thu tháng này<b class="n"><%= Tq.DoanhThuThang.ToString("N0") %> đ</b></div>
        <div class="box kpi">Đơn chờ xác nhận<b class="n"><%= Tq.ChoXacNhan %></b></div>
        <div class="box kpi">Yêu cầu hủy chờ duyệt<b class="n"><%= Tq.YeuCauCho.Count %></b></div>
        <div class="box kpi">Homestay đang hoạt động<b class="n"><%= Tq.HomestayHoatDong %> / <%= Tq.TongHomestay %></b></div>
    </div>

    <div class="mid bd">
        <div class="box">
            <div class="head"><h3>Doanh thu và số đơn đã thanh toán</h3>
                <div><button type="button" class="ky pri" data-k="7">7 ngày</button> <button type="button" class="ky" data-k="30">30 ngày</button></div></div>
            <div class="khung"><canvas id="bdNgay"></canvas></div>
        </div>
        <div class="box">
            <div class="head"><h3>Trạng thái đơn (tất cả)</h3></div>
            <div class="khung"><canvas id="bdTrangThai"></canvas></div>
        </div>
    </div>

    <div class="mid">
        <div class="box tb">
            <h3>Đơn đặt phòng gần đây</h3>
            <table>
                <tr><th>Mã</th><th>Khách hàng</th><th>Homestay</th><th>Tổng tiền</th><th>Trạng thái</th><th></th></tr>
                <asp:Repeater ID="rptDon" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td>#<%# Eval("MaDonDatPhong") %></td>
                            <td><%#: Eval("NguoiDung.HoTen") %></td>
                            <td><%#: Eval("Homestay.TenHomestay") %></td>
                            <td><%# Eval("TongTien", "{0:N0}") %> đ</td>
                            <td><span class="tag"><%#: Eval("TrangThai") %></span></td>
                            <td><a class="nut nut-xem" href='DonDatPhong.aspx?ma=<%# Eval("MaDonDatPhong") %>'>Xem</a></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </table>
        </div>
        <div class="box">
            <h3>Cần xử lý ngay</h3>
            <asp:Repeater ID="rptYeuCau" runat="server">
                <ItemTemplate>
                    <div class="todo">
                        <span class="tag c3">Yêu cầu hủy đơn #<%# Eval("MaDonDatPhong") %></span>
                        <p><b><%#: Eval("DonDatPhong.NguoiDung.HoTen") %></b></p>
                        <p><%#: Eval("LyDoHuy") %></p>
                        <a class="nut nut-xem" href="YeuCauHuy.aspx">Xử lý</a>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <% if (Tq.YeuCauCho.Count == 0) { %><p>Không có yêu cầu hủy nào đang chờ.</p><% } %>
        </div>
    </div>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/4.4.1/chart.umd.min.js"></script>
    <script>
        var dl = <%= Json %>;
        var cot = new Chart(document.getElementById('bdNgay'), {
            data: {
                labels: [], datasets: [
                    { type: 'line', label: 'Số đơn', data: [], yAxisID: 'don', borderColor: '#f59e0b', backgroundColor: '#fff', pointRadius: 4 },
                    { type: 'bar', label: 'Doanh thu (triệu đ)', data: [], backgroundColor: '#93c5fd', borderRadius: 8 }
                ]
            },
            options: {
                maintainAspectRatio: false, interaction: { mode: 'index', intersect: false }, scales: {
                    y: { beginAtZero: true },
                    don: { position: 'right', beginAtZero: true, grid: { display: false }, ticks: { precision: 0 } }
                }
            }
        });
        function chonKy(k) {
            var ds = dl.ngay.slice(-k);
            cot.data.labels = ds.map(function (d) { return d.Ngay; });
            cot.data.datasets[0].data = ds.map(function (d) { return d.SoDon; });
            cot.data.datasets[1].data = ds.map(function (d) { return d.DoanhThu / 1000000; });
            cot.update();
        }
        document.querySelectorAll('.ky').forEach(function (nut) {
            nut.onclick = function () {
                document.querySelectorAll('.ky').forEach(function (n) { n.classList.toggle('pri', n === nut); });
                chonKy(+nut.dataset.k);
            };
        });
        chonKy(7);

        var tong = dl.so.reduce(function (a, b) { return a + b; }, 0);
        new Chart(document.getElementById('bdTrangThai'), {
            type: 'doughnut',
            data: {
                labels: dl.ten.map(function (t, i) { return t + ': ' + dl.so[i] + ' (' + (tong ? Math.round(dl.so[i] * 100 / tong) : 0) + '%)'; }),
                datasets: [{ data: dl.so, backgroundColor: ['#10b981', '#1f6f9f', '#f59e0b', '#64748b', '#ef4444'] }]
            },
            options: { maintainAspectRatio: false, cutout: '68%', plugins: { legend: { position: 'bottom' } } },
            plugins: [{
                id: 'giua', afterDatasetsDraw: function (c) {
                    var p = c.getDatasetMeta(0).data[0], x = c.ctx;
                    x.save(); x.textAlign = 'center'; x.fillStyle = '#1e3548';
                    x.font = 'bold 24px sans-serif'; x.fillText(tong, p.x, p.y);
                    x.font = '12px sans-serif'; x.fillText('Tổng đơn', p.x, p.y + 20);
                    x.restore();
                }
            }]
        });
    </script>
</asp:Content>
