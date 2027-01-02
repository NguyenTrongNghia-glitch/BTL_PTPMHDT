// Lịch trống phía khách. Dữ liệu mẫu, chưa nối database.
(function () {
    var box = document.getElementById('m4Lich');
    if (!box) return;

    var $ = function (id) { return document.getElementById(id); };
    var nhan = $(box.dataset.in), tra = $(box.dataset.out);

    // Các khoảng đã có người đặt [ngày nhận, ngày trả) - không chứa thông tin khách
    var BAN = [['2027-01-03', '2027-01-05'], ['2027-01-09', '2027-01-11'], ['2027-01-19', '2027-01-22']];
    var pad = function (n) { return String(n).padStart(2, '0'); };
    var iso = function (d) { return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate()); };
    var homNay = iso(new Date());
    var chon = nhan.value || homNay;
    var thang = new Date(+chon.slice(0, 4), +chon.slice(5, 7) - 1, 1);
    var batDau = '';   // ngày nhận vừa bấm, đang chờ bấm ngày trả

    function ve() {
        var nam = thang.getFullYear(), m = thang.getMonth();
        $('m4Month').textContent = 'Lịch trống tháng ' + pad(m + 1) + '/' + nam;
        var html = ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN'].map(function (t) { return '<b>' + t + '</b>'; }).join('');
        html += new Array((thang.getDay() + 6) % 7 + 1).join('<span></span>');
        for (var d = 1, het = new Date(nam, m + 1, 0).getDate(); d <= het; d++) {
            var ds = nam + '-' + pad(m + 1) + '-' + pad(d);
            var ban = ds < homNay || BAN.some(function (k) { return ds >= k[0] && ds < k[1]; });
            var sel = batDau ? ds === batDau : ds >= nhan.value && ds <= tra.value;
            html += '<button type="button" data-ngay="' + ds + '"' + (ban ? ' disabled' : '') +
                (sel ? ' class="sel"' : '') + '>' + d + '</button>';
        }
        $('m4Grid').innerHTML = html;
    }

    $('m4Grid').addEventListener('click', function (e) {
        var ds = e.target.dataset.ngay;
        if (!ds) return;
        if (!batDau || ds <= batDau) { batDau = ds; ve(); return; }
        if (BAN.some(function (k) { return batDau < k[1] && ds > k[0]; })) {
            batDau = ds; ve(); return;   // khoảng chọn đè lên ngày đã đặt: chọn lại
        }
        nhan.value = batDau;
        tra.value = ds;
        batDau = '';
        // Gọi đúng sự kiện sẵn có để máy chủ tính lại tổng tiền
        tra.dispatchEvent(new Event('change'));
        ve();
    });
    $('m4Prev').addEventListener('click', function () { thang.setMonth(thang.getMonth() - 1); ve(); });
    $('m4Next').addEventListener('click', function () { thang.setMonth(thang.getMonth() + 1); ve(); });

    ve();
})();
