using System.Collections.Generic;
using System.Linq;
using Application.Constants;
using Application.Interfaces.Repositories;

namespace Application.Services
{
    public class DoanhThuService
    {
        private readonly IThongKeRepository _repo;
        public DoanhThuService(IThongKeRepository repo) { _repo = repo; }

        // Các đơn đã thanh toán, mới nhất trước (tính theo ngày thanh toán)
        public List<object> LayDonDaThanhToan()
        {
            return _repo.LayDon()
                .Where(d => d.ThanhToan != null && d.ThanhToan.NgayThanhToan.HasValue
                    && d.ThanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan)
                .OrderByDescending(d => d.ThanhToan.NgayThanhToan)
                .Select(d => (object)new
                {
                    ma = d.MaDonDatPhong,
                    khach = d.NguoiDung.HoTen,
                    sdt = d.NguoiDung.SoDienThoai,
                    nha = d.Homestay.TenHomestay,
                    ngay = d.ThanhToan.NgayThanhToan.Value.ToString("yyyy-MM-dd"),
                    dem = (d.NgayTraPhong.Date - d.NgayNhanPhong.Date).Days,
                    pt = d.ThanhToan.PhuongThuc,
                    gd = d.ThanhToan.MaGiaoDich,
                    tien = d.ThanhToan.SoTien,
                    tt = d.TrangThai
                }).ToList();
        }
    }
}
