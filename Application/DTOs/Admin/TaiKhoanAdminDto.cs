using System.Collections.Generic;

namespace Application.DTOs.Admin
{
    // Không chứa mật khẩu vì dữ liệu này được gửi xuống trình duyệt
    public class TaiKhoanAdminDto
    {
        public int MaNguoiDung { get; set; }
        public string HoTen { get; set; }
        public string TenDangNhap { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
        public string NgayTao { get; set; }
        public int SoDonHuy { get; set; }
        public decimal DaThanhToan { get; set; }
        public bool DuocKhoa { get; set; }
        public bool DuocXoa { get; set; }
        public List<DonCuaKhachDto> Don { get; set; }
    }

    public class DonCuaKhachDto
    {
        public int Ma { get; set; }
        public string Homestay { get; set; }
        public string Nhan { get; set; }
        public string Tra { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }
    }
}
