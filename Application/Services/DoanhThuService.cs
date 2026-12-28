using System;
using Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using Application.Constants;
using Application.Interfaces.Repositories;

namespace Application.Services
{
    public class KhoanThu
    {
        public DonDatPhong Don;
        public DateTime Ngay;
        public decimal SoTien;
        public string Loai;
    }

    public class DoanhThuService
    {
        private readonly IThongKeRepository _repo;
        public DoanhThuService(IThongKeRepository repo) { _repo = repo; }

        // Mỗi đơn có tối đa 2 khoản thu: tiền cọc (ngày nhận cọc) và phần còn lại (ngày check-in)
        public static IEnumerable<KhoanThu> LayKhoanThu(IEnumerable<DonDatPhong> dsDon)
        {
            foreach (DonDatPhong d in dsDon)
            {
                ThanhToan t = d.ThanhToan;

                if (t == null || t.TrangThai == MaTrangThai.ThanhToanDaHoanTien)
                    continue;

                decimal daCoc = 0;

                if (t.NgayCoc.HasValue)
                {
                    daCoc = t.TienCoc ?? 0;
                    yield return new KhoanThu { Don = d, Ngay = t.NgayCoc.Value, SoTien = daCoc, Loai = "Cọc" };
                }

                if (t.TrangThai == MaTrangThai.ThanhToanDaThanhToan && t.NgayThanhToan.HasValue)
                {
                    yield return new KhoanThu
                    {
                        Don = d,
                        Ngay = t.NgayThanhToan.Value,
                        SoTien = t.SoTien - daCoc,
                        Loai = daCoc > 0 ? "Còn lại" : "Toàn bộ"
                    };
                }
            }
        }

        // Các khoản đã thu, mới nhất trước
        public List<object> LayDonDaThanhToan()
        {
            return LayKhoanThu(_repo.LayDon())
                .OrderByDescending(k => k.Ngay)
                .Select(k => (object)new
                {
                    id = k.Don.MaDonDatPhong + "-" + k.Loai,
                    ma = k.Don.MaDonDatPhong,
                    khach = k.Don.NguoiDung.HoTen,
                    sdt = k.Don.NguoiDung.SoDienThoai,
                    nha = k.Don.Homestay.TenHomestay,
                    ngay = k.Ngay.ToString("yyyy-MM-dd"),
                    dem = (k.Don.NgayTraPhong.Date - k.Don.NgayNhanPhong.Date).Days,
                    pt = k.Don.ThanhToan.PhuongThuc,
                    gd = k.Don.ThanhToan.MaGiaoDich,
                    loai = k.Loai,
                    tien = k.SoTien,
                    tt = k.Don.TrangThai
                }).ToList();
        }
    }
}
