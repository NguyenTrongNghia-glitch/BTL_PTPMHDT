using System;

namespace Application.DTOs.Admin
{
    // Dữ liệu một đơn đặt phòng để hiển thị trong trang Admin
    public class DonAdminDto
    {
        public int MaDonDatPhong { get; set; }
        public string TenKhach { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string TenHomestay { get; set; }
        public DateTime NgayDat { get; set; }
        public DateTime NgayNhanPhong { get; set; }
        public DateTime NgayTraPhong { get; set; }
        public int SoLuongKhach { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }
        public string GhiChu { get; set; }

        // COD hoặc QR; null nếu khách chưa chọn phương thức
        public string PhuongThuc { get; set; }

        // Trạng thái của bản ghi thanh toán, hoặc "Chưa thanh toán" nếu chưa có
        public string TrangThaiThanhToan { get; set; }
        public decimal? TienCoc { get; set; }
        public bool DaThanhToan { get; set; }
        public bool CoYeuCauHuyChoDuyet { get; set; }

        // Khách đã chuyển tiền (hoặc đã ghi nhận thanh toán) nên hủy đơn thì phải hoàn lại
        public bool CanHoanTien { get; set; }
    }
}
