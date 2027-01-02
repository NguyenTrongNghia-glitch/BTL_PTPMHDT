// Box chat hỗ trợ khách. Mọi nội dung đưa ra màn hình đều dùng textContent
(function () {
    var box = document.getElementById('chatHoTro');
    if (!box) return;

    var khung = box.querySelector('.cht-khung'), ds = box.querySelector('.cht-ds');
    var o = box.querySelector('input'), nutGui = box.querySelector('.cht-gui');
    var dangGui = false;

    function them(chu, lop) {
        var d = document.createElement('div');
        d.className = 'cht-tin ' + lop;
        d.textContent = chu;
        ds.appendChild(d);
        ds.scrollTop = ds.scrollHeight;
        return d;
    }

    function gui(cau) {
        cau = cau.trim();
        if (!cau || dangGui) return;

        them(cau, 'khach');
        var cho = them('Đang trả lời...', 'bot');
        dangGui = nutGui.disabled = true;
        o.value = '';

        fetch(box.dataset.url, {
            method: 'POST',
            credentials: 'same-origin',
            headers: { 'X-Requested-With': 'chat', 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
            body: 'cau=' + encodeURIComponent(cau)
        })
            .then(function (r) { return r.json(); })
            .then(function (kq) { cho.textContent = kq.traLoi; })
            .catch(function () { cho.textContent = 'Không gửi được. Bạn thử lại nhé.'; })
            .then(function () { dangGui = nutGui.disabled = false; ds.scrollTop = ds.scrollHeight; });
    }

    box.querySelector('.cht-mo').addEventListener('click', function () {
        khung.hidden = !khung.hidden;
        if (!khung.hidden && o) o.focus();
    });
    box.querySelector('.cht-dong').addEventListener('click', function () { khung.hidden = true; });

    if (!o) return;   // chưa đăng nhập

    nutGui.addEventListener('click', function () { gui(o.value); });
    // Box nằm trong trang ASP.NET: Enter không được gửi cả form
    o.addEventListener('keydown', function (e) {
        if (e.key === 'Enter') { e.preventDefault(); gui(o.value); }
    });
    box.querySelectorAll('[data-hoi]').forEach(function (b) {
        b.addEventListener('click', function () { gui(b.dataset.hoi); });
    });
})();
