using System;

namespace Application.DTOs.Admin
{
    public class HoaDonDto
    {
        public int MaDon { get; set; }
        public string MaHoaDon { get; set; }
        public string TenKhach { get; set; }
        public string SoDienThoai { get; set; }
        public string TenHomestay { get; set; }
        public DateTime NgayNhanPhong { get; set; }
        public DateTime NgayTraPhong { get; set; }
        public int SoDem { get; set; }
        public decimal TienGoc { get; set; }
        public decimal TienGiam { get; set; }
        public string MaCode { get; set; }
        public decimal TongTien { get; set; }
        public decimal DaThu { get; set; }
        public decimal ConLai { get; set; }
        public string PhuongThuc { get; set; }
        public string TrangThai { get; set; }

        // Ngày thu tiền gần nhất; chưa thu thì là ngày đặt
        public DateTime Ngay { get; set; }

        public bool CoTheNhanCoc { get; set; }
        public bool CoTheThuNot { get; set; }
    }
}
