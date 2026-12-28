
using System;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class ThanhToanService : IThanhToanService
    {
        private readonly IThanhToanRepository _repository;

        public ThanhToanService(IThanhToanRepository repository)
        {
            _repository = repository;
        }

        public string TaoYeuCauThanhToan(
            int maNguoiDung,
            int maDonDatPhong,
            string phuongThuc,
            string maGiaoDich)
        {
            // 1. Kiểm tra đầu vào
            if (maNguoiDung <= 0 || maDonDatPhong <= 0)
                return "Thông tin đơn hàng không hợp lệ.";

            if (string.IsNullOrWhiteSpace(phuongThuc))
                return "Vui lòng chọn phương thức thanh toán.";

            phuongThuc = phuongThuc.Trim().ToUpperInvariant();

            if (phuongThuc != "QR")
                return "Tiền cọc chỉ thanh toán bằng mã QR.";

            // 2. Kiểm tra đơn đặt phòng
            DonDatPhong don =
                _repository.LayDonDatPhongCuaNguoiDung(
                    maDonDatPhong,
                    maNguoiDung);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (don.TrangThai == "Đã hủy"
                || don.TrangThai == "Đã từ chối")
            {
                return "Đơn hàng đã bị hủy hoặc từ chối.";
            }

            // 3. Kiểm tra đã có yêu cầu thanh toán chưa
            ThanhToan thanhToan =
                _repository.LayTheoMaDon(maDonDatPhong);

            // Đơn cũ chọn COD nhưng chưa thu cọc thì được chuyển sang QR
            bool codChuaCoc = thanhToan != null
                && thanhToan.PhuongThuc == "COD"
                && !thanhToan.NgayCoc.HasValue
                && thanhToan.TrangThai != "Đã thanh toán";

            if (thanhToan != null && !codChuaCoc)
            {
                return "Đơn hàng đã có yêu cầu thanh toán. Không thể gửi lại.";
            }

            // 4. Sinh mã giao dịch QR tự động
            string maGiaoDichMoi =
                "QR"
                + DateTime.Now.ToString("yyyyMMddHHmmss")
                + Guid.NewGuid().ToString("N").Substring(0, 8);

            // 5. Tạo (hoặc cập nhật) yêu cầu thanh toán và lưu
            bool taoMoi = thanhToan == null;

            if (taoMoi)
                thanhToan = new ThanhToan { MaDonDatPhong = maDonDatPhong };

            thanhToan.PhuongThuc = phuongThuc;
            thanhToan.SoTien = don.TongTien;
            thanhToan.MaGiaoDich = maGiaoDichMoi;
            thanhToan.NgayThanhToan = null;
            thanhToan.TrangThai = "Chờ xác nhận";

            try
            {
                if (taoMoi)
                    _repository.Them(thanhToan);
                else
                    _repository.CapNhat(thanhToan);
            }
            catch (Exception)
            {
                return "Không thể tạo yêu cầu thanh toán. Vui lòng thử lại.";
            }

            return "Đã tạo yêu cầu đặt cọc QR mô phỏng. Mã giao dịch: "
                + maGiaoDichMoi
                + ". Vui lòng chờ Admin xác nhận.";
        }
    }
}
