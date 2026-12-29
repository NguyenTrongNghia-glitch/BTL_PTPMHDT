using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using Application.Constants;
using Application.DTOs;
using Application.DTOs.Admin;
using Application.Interfaces.Services;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;

namespace Presentation.Admin
{
    // Chỉ tài khoản có VaiTro = "Admin" mới vào được
    public partial class DonDatPhong : AdminRequiredPage
    {
        private Infrastructure.Data.DbContext _context;
        private IQuanTriDonService _service;

        protected void Page_Load(object sender, EventArgs e)
        {
            _service = HomestayServiceFactory.CreateQuanTriDonService(out _context);

            if (!IsPostBack)
            {
                DocBoLocTuUrl();
            }
        }

        // Chạy sau khi các nút đã xử lý xong, nên danh sách và chi tiết luôn đúng dữ liệu mới
        protected override void OnPreRender(EventArgs e)
        {
            HienThiDanhSach();
            HienThiChiTiet();
            base.OnPreRender(e);
        }

        private void DocBoLocTuUrl()
        {
            txtTim.Text = Request.QueryString["tim"] ?? "";
            txtTuNgay.Text = Request.QueryString["tu"] ?? "";
            txtDenNgay.Text = Request.QueryString["den"] ?? "";

            ddlTrangThai.ClearSelection();
            ListItem item = ddlTrangThai.Items.FindByValue(Request.QueryString["trangThai"] ?? "");

            if (item != null)
                item.Selected = true;
        }

        private static readonly string[] MaTab = { "all", "pending", "cancel_req", "confirmed", "completed" };
        private static readonly string[] NhanKpi = { "Tổng đơn", "Chờ xác nhận", "Có yêu cầu hủy", "Đã xác nhận", "Đã hoàn thành" };
        private static readonly string[] NhanTab = { "Tất cả", "Chờ xác nhận", "Yêu cầu hủy", "Đã xác nhận", "Đã hoàn thành" };

        private string TabHienTai
        {
            get { return Request.QueryString["tab"] ?? "all"; }
        }

        private static string TrangThaiCuaTab(string tab)
        {
            switch (tab)
            {
                case "pending": return MaTrangThai.DonChoXacNhan;
                case "confirmed": return MaTrangThai.DonDaXacNhan;
                case "completed": return MaTrangThai.DonDaHoanThanh;
                default: return "";
            }
        }

        private void HienThiDanhSach()
        {
            string tab = TabHienTai;
            string trangThai = TrangThaiCuaTab(tab);
            if (trangThai == "")
                trangThai = ddlTrangThai.SelectedValue;

            var danhSach = _service.LayDanhSach(
                txtTim.Text,
                trangThai,
                LayNgay(txtTuNgay.Text),
                LayNgay(txtDenNgay.Text)).ToList();

            if (tab == "cancel_req")
            {
                danhSach = danhSach.Where(x => x.CoYeuCauHuyChoDuyet).ToList();
            }
            else if (tab == "all" && ddlTrangThai.SelectedValue == "")
            {
                danhSach = danhSach
                    .Where(x => x.TrangThai != MaTrangThai.DonDaHuy && x.TrangThai != MaTrangThai.DonDaTuChoi)
                    .ToList();
            }

            var trang = PhanTrang<DonAdminDto>.Tao(
                danhSach,
                PhanTrangHelper.LayTrang(Request),
                10);

            rptDon.DataSource = trang.DuLieu;
            rptDon.DataBind();

            litPhanTrang.Text = PhanTrangHelper.TaoHtml(
                Request,
                trang.TrangHienTai,
                trang.TongSoTrang);

            pnlKhongCo.Visible = danhSach.Count == 0;
        }

        // Đếm cho KPI và tab. Không tính đơn đã hủy và đã từ chối, giống mẫu.
        private Dictionary<string, int> DemTheoTab()
        {
            var ds = _service.LayDanhSach(null, "", null, null)
                .Where(x => x.TrangThai != MaTrangThai.DonDaHuy && x.TrangThai != MaTrangThai.DonDaTuChoi)
                .ToList();

            return new Dictionary<string, int>
            {
                { "all", ds.Count },
                { "pending", ds.Count(x => x.TrangThai == MaTrangThai.DonChoXacNhan) },
                { "cancel_req", ds.Count(x => x.CoYeuCauHuyChoDuyet) },
                { "confirmed", ds.Count(x => x.TrangThai == MaTrangThai.DonDaXacNhan) },
                { "completed", ds.Count(x => x.TrangThai == MaTrangThai.DonDaHoanThanh) }
            };
        }

        // Link tab giữ lại tìm kiếm và khoảng ngày, bỏ bộ lọc trạng thái
        private string LienKetTab(string tab)
        {
            return ResolveUrl("~/Admin/DonDatPhong.aspx")
                + "?tab=" + tab
                + "&tim=" + HttpUtility.UrlEncode(txtTim.Text)
                + "&tu=" + HttpUtility.UrlEncode(txtTuNgay.Text)
                + "&den=" + HttpUtility.UrlEncode(txtDenNgay.Text);
        }

        protected string TaoKpi()
        {
            var dem = DemTheoTab();

            return string.Concat(Enumerable.Range(0, MaTab.Length).Select(i =>
                "<a class=\"kpi" + (TabHienTai == MaTab[i] ? " on" : "") + "\" href=\""
                + LienKetTab(MaTab[i]) + "\"><small>" + NhanKpi[i] + "</small><b>"
                + dem[MaTab[i]] + "</b></a>"));
        }

        protected string TaoTab()
        {
            var dem = DemTheoTab();

            return string.Concat(Enumerable.Range(0, MaTab.Length).Select(i =>
                "<a class=\"tab" + (TabHienTai == MaTab[i] ? " on" : "") + "\" href=\""
                + LienKetTab(MaTab[i]) + "\">" + NhanTab[i] + " <span>"
                + dem[MaTab[i]] + "</span></a>"));
        }

        protected string NutThaoTac(object ma, object trangThai, object phuongThuc, object coYeuCau)
        {
            if (Convert.ToBoolean(coYeuCau))
            {
                return "<a class=\"nut nut-duyet do\" href=\""
                    + ResolveUrl("~/Admin/YeuCauHuy.aspx") + "\">Duyệt hủy</a>";
            }

            if (Convert.ToString(trangThai) == MaTrangThai.DonChoXacNhan
                && Convert.ToString(phuongThuc) == MaTrangThai.PhuongThucQr)
            {
                return "<a class=\"nut nut-duyet\" href=\"" + LienKet(ma) + "\">Duyệt</a>";
            }

            return "";
        }

        private void HienThiChiTiet()
        {
            int ma = MaDonDangXem();
            DonAdminDto don = ma > 0 ? _service.LayChiTiet(ma) : null;

            pnlChiTiet.Visible = don != null;

            if (don == null)
                return;

            litTieuDe.Text = "#" + don.MaDonDatPhong + ", " + MaHoa(don.TenKhach);
            lblKhach.Text = MaHoa(don.TenKhach);
            lblEmail.Text = MaHoa(don.Email);
            lblSoDienThoai.Text = MaHoa(don.SoDienThoai);
            lblHomestay.Text = MaHoa(don.TenHomestay);
            lblSoDem.Text = (don.NgayTraPhong.Date - don.NgayNhanPhong.Date).Days
                + " đêm, " + don.SoLuongKhach + " khách";
            lblNgay.Text = "Nhận " + DinhNgay(don.NgayNhanPhong) + ", trả " + DinhNgay(don.NgayTraPhong);
            litNgayDat.Text = DinhNgay(don.NgayDat);

            lblTongTien.Text = DinhTien(don.TongTien);
            lblThanhToan.Text = don.PhuongThuc == null
                ? "Khách chưa chọn phương thức"
                : don.PhuongThuc + " - " + don.TrangThaiThanhToan;
            lblTrangThai.Text = MaHoa(don.TrangThai);
            lblTrangThai.CssClass = "tag " + CssTrangThai(don.TrangThai);
            lblGhiChu.Text = string.IsNullOrEmpty(don.GhiChu) ? "Không có" : MaHoa(don.GhiChu);

            lblCanhBao.Visible = don.CoYeuCauHuyChoDuyet;
            lblCanhBao.Text = "Đơn này có yêu cầu hủy đang chờ duyệt. Xử lý ở mục Yêu cầu hủy.";

            bool choXacNhan = don.TrangThai == MaTrangThai.DonChoXacNhan;
            bool daXacNhan = don.TrangThai == MaTrangThai.DonDaXacNhan;
            bool daHoanThanh = don.TrangThai == MaTrangThai.DonDaHoanThanh;

            bool denNgayNhan = DateTime.Today >= don.NgayNhanPhong.Date;

            btnGhiNhan.Text = don.TrangThaiThanhToan == QuyTacDatCoc.TrangThaiDaCoc
                ? "Khách check-in, thu phần còn lại"
                : "Khách check-in, thu đủ 100%";

            if (don.TienCoc.HasValue && don.TrangThaiThanhToan == QuyTacDatCoc.TrangThaiDaCoc)
                lblThanhToan.Text += " " + DinhTien(don.TienCoc.Value)
                    + ", còn lại " + DinhTien(don.TongTien - don.TienCoc.Value);

            bool coCocQr = don.PhuongThuc == MaTrangThai.PhuongThucQr;
            btnXacNhan.Visible = choXacNhan && coCocQr && !don.CoYeuCauHuyChoDuyet;
            btnTuChoi.Visible = choXacNhan;
            btnHuy.Visible = choXacNhan;
            btnHoanThanh.Visible = daXacNhan && don.DaThanhToan
                && DateTime.Today >= don.NgayTraPhong.Date;
            btnKhongDen.Visible = daXacNhan && !don.DaThanhToan && denNgayNhan;
            btnGhiNhan.Visible = (daXacNhan || daHoanThanh)
                && !don.DaThanhToan
                && denNgayNhan;

            // Giải thích vì sao chưa có nút thao tác tiếp theo
            string huongDan = "";
            if (choXacNhan && !coCocQr)
                huongDan = "Khách chưa gửi yêu cầu cọc QR nên chưa xác nhận được.";
            else if (daXacNhan && !don.DaThanhToan && !denNgayNhan)
                huongDan = "Nút check-in sẽ hiện từ ngày " + DinhNgay(don.NgayNhanPhong) + ".";
            else if (daXacNhan && don.DaThanhToan && DateTime.Today < don.NgayTraPhong.Date)
                huongDan = "Đã thu đủ tiền. Nút hoàn thành sẽ hiện từ ngày " + DinhNgay(don.NgayTraPhong) + ".";
            else if (!choXacNhan && !daXacNhan && !(daHoanThanh && !don.DaThanhToan))
                huongDan = "Đơn đã đóng, không còn thao tác.";
            lblHuongDan.Text = huongDan;
            lblHuongDan.Visible = huongDan.Length > 0;
        }

        // Giữ bộ lọc và số trang khi mở hoặc đóng khung chi tiết
        protected string LienKet(object ma)
        {
            var thamSo = HttpUtility.ParseQueryString(Request.Url.Query);
            thamSo.Remove("ma");
            if (ma != null) thamSo["ma"] = ma.ToString();
            return Request.Url.AbsolutePath + "?" + thamSo;
        }

        protected void btnLoc_Click(object sender, EventArgs e)
        {
            Response.Redirect(ResolveUrl("~/Admin/DonDatPhong.aspx")
                + "?tim=" + HttpUtility.UrlEncode(txtTim.Text.Trim())
                + "&trangThai=" + HttpUtility.UrlEncode(ddlTrangThai.SelectedValue)
                + "&tu=" + HttpUtility.UrlEncode(txtTuNgay.Text)
                + "&den=" + HttpUtility.UrlEncode(txtDenNgay.Text));
        }

        protected void btnXoaLoc_Click(object sender, EventArgs e)
        {
            Response.Redirect(ResolveUrl("~/Admin/DonDatPhong.aspx"));
        }

        protected void btnXacNhan_Click(object sender, EventArgs e)
        {
            HienThiThongBao(_service.XacNhan(MaDonDangXem()));
        }

        protected void btnTuChoi_Click(object sender, EventArgs e)
        {
            HienThiThongBao(_service.TuChoi(MaDonDangXem()));
        }

        protected void btnHuy_Click(object sender, EventArgs e)
        {
            HienThiThongBao(_service.HuyDon(MaDonDangXem()));
        }

        protected void btnHoanThanh_Click(object sender, EventArgs e)
        {
            HienThiThongBao(_service.DanhDauHoanThanh(MaDonDangXem()));
        }

        protected void btnKhongDen_Click(object sender, EventArgs e)
        {
            HienThiThongBao(_service.KhachKhongDen(MaDonDangXem()));
        }

        protected void btnGhiNhan_Click(object sender, EventArgs e)
        {
            HienThiThongBao(_service.GhiNhanDaThanhToan(MaDonDangXem()));
        }

        private void HienThiThongBao(string noiDung)
        {
            pnlThongBao.Visible = true;
            litThongBao.Text = HttpUtility.HtmlEncode(noiDung);
        }

        private int MaDonDangXem()
        {
            int ma;

            return int.TryParse(Request.QueryString["ma"], out ma) ? ma : 0;
        }

        private static DateTime? LayNgay(string text)
        {
            DateTime ngay;

            bool hopLe = DateTime.TryParseExact(
                (text ?? "").Trim(),
                new[] { "dd/MM/yyyy", "yyyy-MM-dd" },
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out ngay);

            return hopLe ? ngay : (DateTime?)null;
        }

        // Các hàm dưới đây được gọi từ phần khai báo của Repeater
        protected string MaHoa(object giaTri)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(giaTri));
        }

        protected string DinhTien(object giaTri)
        {
            return Convert.ToDecimal(giaTri).ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";
        }

        protected string DinhNgay(object giaTri)
        {
            return Convert.ToDateTime(giaTri).ToString("dd/MM/yyyy");
        }

        protected string CssTrangThai(object giaTri)
        {
            switch (Convert.ToString(giaTri))
            {
                case MaTrangThai.DonChoXacNhan:
                    return "c0";
                case MaTrangThai.DonDaHoanThanh:
                    return "c2";
                case MaTrangThai.DonDaHuy:
                case MaTrangThai.DonDaTuChoi:
                    return "c3";
                default:
                    return "";
            }
        }

        protected string DauYeuCauHuy(object coYeuCau)
        {
            return Convert.ToBoolean(coYeuCau)
                ? "<br /><small>Có yêu cầu hủy</small>"
                : "";
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_context != null)
                _context.Dispose();

            base.OnUnload(e);
        }
    }
}
