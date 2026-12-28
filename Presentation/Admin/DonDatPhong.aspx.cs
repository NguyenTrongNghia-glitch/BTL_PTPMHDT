using System;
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

        private void HienThiDanhSach()
        {
            var danhSach = _service.LayDanhSach(
                txtTim.Text,
                ddlTrangThai.SelectedValue,
                LayNgay(txtTuNgay.Text),
                LayNgay(txtDenNgay.Text));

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

        private void HienThiChiTiet()
        {
            int ma = MaDonDangXem();
            DonAdminDto don = ma > 0 ? _service.LayChiTiet(ma) : null;

            pnlChiTiet.Visible = don != null;

            if (don == null)
                return;

            litTieuDe.Text = "Đơn #" + don.MaDonDatPhong;
            lblKhach.Text = don.TenKhach;
            lblEmail.Text = don.Email;
            lblSoDienThoai.Text = don.SoDienThoai;
            lblHomestay.Text = don.TenHomestay;
            lblNgay.Text = DinhNgay(don.NgayNhanPhong) + " - " + DinhNgay(don.NgayTraPhong)
                + " (" + don.SoLuongKhach + " khách)";
            lblTongTien.Text = DinhTien(don.TongTien);
            lblThanhToan.Text = don.PhuongThuc == null
                ? "Khách chưa chọn phương thức"
                : don.PhuongThuc + " - " + don.TrangThaiThanhToan;
            lblTrangThai.Text = don.TrangThai;
            lblGhiChu.Text = string.IsNullOrEmpty(don.GhiChu) ? "Không có" : don.GhiChu;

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

            btnXacNhan.Visible = choXacNhan;
            btnTuChoi.Visible = choXacNhan;
            btnHuy.Visible = choXacNhan;
            btnHoanThanh.Visible = daXacNhan && don.DaThanhToan
                && DateTime.Today >= don.NgayTraPhong.Date;
            btnKhongDen.Visible = daXacNhan && !don.DaThanhToan && denNgayNhan;
            btnGhiNhan.Visible = (daXacNhan || daHoanThanh)
                && !don.DaThanhToan
                && denNgayNhan;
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
