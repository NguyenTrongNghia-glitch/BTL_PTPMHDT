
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

            if (phuongThuc != "COD" && phuongThuc != "QR")
                return "Phương thức thanh toán không hợp lệ.";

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

            if (thanhToan != null)
            {
                return "Đơn hàng đã có yêu cầu thanh toán. Không thể gửi lại.";
            }

            // 4. Sinh mã giao dịch QR tự động
            string maGiaoDichMoi = null;

            if (phuongThuc == "QR")
            {
                maGiaoDichMoi =
                    "QR"
                    + DateTime.Now.ToString("yyyyMMddHHmmss")
                    + Guid.NewGuid().ToString("N").Substring(0, 8);
            }

            // 5. Tạo yêu cầu thanh toán
            thanhToan = new ThanhToan
            {
                MaDonDatPhong = maDonDatPhong,
                PhuongThuc = phuongThuc,
                SoTien = don.TongTien,
                MaGiaoDich = maGiaoDichMoi,
                NgayThanhToan = null,

                TrangThai = phuongThuc == "COD"
                    ? "Chờ thanh toán"
                    : "Chờ xác nhận"
            };

            // 6. Lưu dữ liệu
            try
            {
                _repository.Them(thanhToan);
            }
            catch (Exception)
            {
                return "Không thể tạo yêu cầu thanh toán. Vui lòng thử lại.";
            }

            // 7. Trả kết quả
            if (phuongThuc == "COD")
            {
                return "Đã gửi yêu cầu thanh toán COD. Vui lòng chờ Admin xác nhận đơn hàng.";
            }

            return "Đã tạo yêu cầu thanh toán QR mô phỏng. Mã giao dịch: "
                + maGiaoDichMoi
                + ". Vui lòng chờ Admin xác nhận.";
        }
    }
}
