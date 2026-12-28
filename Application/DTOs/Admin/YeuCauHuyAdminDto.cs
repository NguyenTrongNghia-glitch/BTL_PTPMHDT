using System;

namespace Application.DTOs.Admin
{
    // Dữ liệu một yêu cầu hủy để hiển thị trong trang Admin
    public class YeuCauHuyAdminDto
    {
        public int MaYeuCauHuy { get; set; }
        public int MaDonDatPhong { get; set; }
        public string TenKhach { get; set; }
        public string TenHomestay { get; set; }
        public string LyDoHuy { get; set; }
        public DateTime NgayYeuCau { get; set; }
        public string TrangThaiYeuCau { get; set; }
        public string TrangThaiDon { get; set; }
        public decimal TongTien { get; set; }
        public string PhuongThuc { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public bool DaThanhToan { get; set; }

        // Khách đã chuyển tiền (hoặc đã ghi nhận thanh toán) nên hủy đơn thì phải hoàn lại
        public bool CanHoanTien { get; set; }
    }
}
