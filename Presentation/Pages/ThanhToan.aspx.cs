
using System;
using System.Globalization;
using Infrastructure.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;
using ThanhToanEntity = Domain.Entities.ThanhToan;

namespace Presentation.Pages
{
    public partial class ThanhToan : UserRequiredPage
    {
        private Infrastructure.Data.DbContext _context;
        private IThanhToanService _thanhToanService;
        private ThanhToanRepository _repository;

        private int MaDonDatPhong
        {
            get
            {
                return int.TryParse(
                    Request.QueryString["id"],
                    out int ma) ? ma : 0;
            }
        }

        private int MaNguoiDung
        {
            get
            {
                return int.TryParse(
                    Convert.ToString(Session["MaNguoiDung"]),
                    out int ma) ? ma : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            _thanhToanService =
                HomestayServiceFactory.CreateThanhToanService(
                    out _context);

            _repository = new ThanhToanRepository(_context);

            if (MaNguoiDung <= 0)
            {
                KhoaThanhToan();
                ThongBao("Phiên đăng nhập không hợp lệ.");
                return;
            }

            if (!IsPostBack)
            {
                HienThiThongTinDon();
            }
        }

        // HIỂN THỊ THÔNG TIN ĐƠN ĐẶT PHÒNG
        private void HienThiThongTinDon()
        {
            if (MaDonDatPhong <= 0)
            {
                ThongBao("Mã đơn đặt phòng không hợp lệ.");
                KhoaThanhToan();
                return;
            }

            var don = _repository.LayDonDatPhongCuaNguoiDung(
                MaDonDatPhong,
                MaNguoiDung);

            if (don == null)
            {
                ThongBao("Không tìm thấy đơn đặt phòng của bạn.");
                KhoaThanhToan();
                return;
            }

            lblMaDon.Text = don.MaDonDatPhong.ToString();
            lblMaDonQR.Text = don.MaDonDatPhong.ToString();

            lblNgayDat.Text =
                don.NgayDat.ToString("dd/MM/yyyy HH:mm");

            lblNgayNhan.Text =
                don.NgayNhanPhong.ToString("dd/MM/yyyy");

            lblNgayTra.Text =
                don.NgayTraPhong.ToString("dd/MM/yyyy");

            lblSoKhach.Text = don.SoLuongKhach.ToString();
            lblTrangThai.Text = don.TrangThai;

            lblTongTien.Text = don.TongTien.ToString(
                "N0",
                CultureInfo.GetCultureInfo("vi-VN")) + " đ";

            var vi = CultureInfo.GetCultureInfo("vi-VN");

            // Đơn có dùng mã thì hiện tiền gốc và số tiền được giảm
            phGiamGia.Visible = don.SoTienGiam > 0;
            if (don.SoTienGiam > 0)
            {
                lblTienGoc.Text = (don.TongTien + don.SoTienGiam).ToString("N0", vi) + " đ";
                lblMaCode.Text = don.MaGiamGia == null ? "" : Server.HtmlEncode(don.MaGiamGia.MaCode);
                lblTienGiam.Text = "- " + don.SoTienGiam.ToString("N0", vi) + " đ";
            }

            decimal tienCoc = QuyTacDatCoc.TinhTienCoc(don.TongTien);
            lblTienQR.Text = tienCoc.ToString("N0", vi) + " đ";
            lblConLai.Text = (don.TongTien - tienCoc).ToString("N0", vi) + " đ";

            // Kiểm tra trạng thái đơn
            if (don.TrangThai == "Đã hủy"
                || don.TrangThai == "Đã từ chối")
            {
                ThongBao(
                    "Đơn hàng đã bị hủy hoặc từ chối. Không thể thanh toán.");

                KhoaThanhToan();
                return;
            }

            // Kiểm tra yêu cầu thanh toán đã tồn tại
            ThanhToanEntity thanhToan =
                _repository.LayTheoMaDon(MaDonDatPhong);

            bool codChuaCoc = thanhToan != null
                && thanhToan.PhuongThuc == "COD"
                && !thanhToan.NgayCoc.HasValue
                && thanhToan.TrangThai != "Đã thanh toán";

            if (thanhToan != null && !codChuaCoc)
            {
                // Đơn cũ đã cọc: hiển thị đúng số tiền đã lưu
                if (thanhToan.TienCoc.HasValue)
                {
                    lblTienQR.Text = thanhToan.TienCoc.Value.ToString("N0", vi) + " đ";
                    lblConLai.Text = (don.TongTien - thanhToan.TienCoc.Value).ToString("N0", vi) + " đ";
                }

                HienThiMaGiaoDich(thanhToan);
                KhoaThanhToan();

                if (thanhToan.TrangThai == "Đã thanh toán")
                {
                    ThongBao(
                        "Đơn hàng đã được Admin xác nhận thanh toán.");
                }
                else if (thanhToan.NgayCoc.HasValue)
                {
                    ThongBao(
                        "Đã nhận tiền cọc. Phần còn lại trả khi nhận phòng.");
                }
                else
                {
                    ThongBao(
                        "Phương thức: " + thanhToan.PhuongThuc
                        + " | Trạng thái thanh toán: "
                        + thanhToan.TrangThai
                        + ". Vui lòng chờ Admin xử lý.");
                }

                return;
            }

            lblMaGiaoDich.Text = "";
            lblMaGiaoDich.Visible = false;

            ThongBao(
                "Quét mã QR để đặt cọc 30%, sau đó bấm \"Tôi đã chuyển cọc\".");
        }

        // HIỂN THỊ MÃ GIAO DỊCH QR
        private void HienThiMaGiaoDich(ThanhToanEntity thanhToan)
        {
            bool laQR = thanhToan.PhuongThuc == "QR";

            lblMaGiaoDich.Text = laQR
                ? Server.HtmlEncode(
                    thanhToan.MaGiaoDich ?? "Không có mã giao dịch")
                : "";

            lblMaGiaoDich.Visible = laQR;
        }

        // KHÓA CHỨC NĂNG THANH TOÁN
        private void KhoaThanhToan()
        {
            btnGuiYeuCau.Enabled = false;
        }

        // KHÁCH GỬI YÊU CẦU THANH TOÁN
        protected void BtnGuiYeuCau_Click(
            object sender,
            EventArgs e)
        {
            if (MaNguoiDung <= 0 || MaDonDatPhong <= 0)
            {
                ThongBao(
                    "Thông tin người dùng hoặc đơn hàng không hợp lệ.");
                return;
            }

            // Kiểm tra trùng yêu cầu nằm trong service
            // Service tự động sinh mã QR
            string ketQua =
                _thanhToanService.TaoYeuCauThanhToan(
                    MaNguoiDung,
                    MaDonDatPhong,
                    "QR",
                    null);

            ThongBao(ketQua);

            // Đọc lại yêu cầu sau khi lưu
            ThanhToanEntity thanhToanMoi =
                _repository.LayTheoMaDon(MaDonDatPhong);

            if (thanhToanMoi != null)
            {
                HienThiMaGiaoDich(thanhToanMoi);

                KhoaThanhToan();
            }
        }

        // HIỂN THỊ THÔNG BÁO
        private void ThongBao(string noiDung)
        {
            lblThongBao.Text = Server.HtmlEncode(noiDung);
            lblThongBao.Visible = true;
        }

        // GIẢI PHÓNG DB CONTEXT
        protected override void OnUnload(EventArgs e)
        {
            if (_context != null)
            {
                _context.Dispose();
            }

            base.OnUnload(e);
        }
    }
}
