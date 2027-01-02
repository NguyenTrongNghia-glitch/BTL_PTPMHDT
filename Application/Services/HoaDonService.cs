using System;
using System.Collections.Generic;
using System.Linq;
using Application.Constants;
using Application.DTOs.Admin;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Services
{
    // Hóa đơn không có bảng riêng: mỗi đơn đã gửi yêu cầu thanh toán là một hóa đơn
    public class HoaDonService
    {
        public const string ChoXacNhan = "Chờ xác nhận";
        public const string DaDatCoc = "Đã đặt cọc";
        public const string DaThanhToan = "Đã thanh toán";
        public const string DaHoanTien = "Đã hoàn tiền";
        public const string GiuCoc = "Giữ cọc";
        public const string DaHuy = "Đã hủy";

        private readonly IQuanTriDonRepository _repo;

        public HoaDonService(IQuanTriDonRepository repo)
        {
            _repo = repo;
        }

        public List<HoaDonDto> LayTatCa()
        {
            return _repo.LayTatCaDon()
                .Where(x => x.ThanhToan != null)
                .Select(x => Tao(x, DateTime.Today))
                .OrderByDescending(x => x.Ngay)
                .ThenByDescending(x => x.MaDon)
                .ToList();
        }

        public static List<HoaDonDto> Loc(
            IEnumerable<HoaDonDto> ds,
            string tuKhoa,
            string phuongThuc,
            string trangThai,
            DateTime? tuNgay,
            DateTime? denNgay)
        {
            string khoa = (tuKhoa ?? "").Trim();

            if (khoa.Length > 0)
                ds = ds.Where(x => Chua(x.MaHoaDon, khoa) || Chua(x.TenKhach, khoa));
            if (!string.IsNullOrEmpty(phuongThuc))
                ds = ds.Where(x => x.PhuongThuc == phuongThuc);
            if (!string.IsNullOrEmpty(trangThai))
                ds = ds.Where(x => x.TrangThai == trangThai);
            if (tuNgay.HasValue)
                ds = ds.Where(x => x.Ngay.Date >= tuNgay.Value.Date);
            if (denNgay.HasValue)
                ds = ds.Where(x => x.Ngay.Date <= denNgay.Value.Date);

            return ds.ToList();
        }

        public static HoaDonDto Tao(DonDatPhong don, DateTime homNay)
        {
            ThanhToan t = don.ThanhToan;
            bool daHuy = don.TrangThai == MaTrangThai.DonDaHuy
                || don.TrangThai == MaTrangThai.DonDaTuChoi;
            bool hoan = t.TrangThai == MaTrangThai.ThanhToanDaHoanTien;
            bool traDu = t.TrangThai == MaTrangThai.ThanhToanDaThanhToan;
            bool coCho = don.YeuCauHuys.Any(x => x.TrangThai == MaTrangThai.YeuCauChoDuyet);

            decimal daThu = hoan ? 0
                : traDu ? t.SoTien
                : t.NgayCoc.HasValue ? (t.TienCoc ?? 0)
                : 0;

            string trangThai = hoan ? DaHoanTien
                : daHuy ? (t.NgayCoc.HasValue ? GiuCoc : DaHuy)
                : traDu ? DaThanhToan
                : t.NgayCoc.HasValue ? DaDatCoc
                : ChoXacNhan;

            DateTime? ngayThu = t.NgayThanhToan ?? t.NgayCoc;

            return new HoaDonDto
            {
                MaDon = don.MaDonDatPhong,
                MaHoaDon = "HD-" + don.NgayDat.Year + "-" + don.MaDonDatPhong.ToString("D3"),
                TenKhach = don.NguoiDung == null ? "" : don.NguoiDung.HoTen,
                SoDienThoai = don.NguoiDung == null ? "" : don.NguoiDung.SoDienThoai,
                TenHomestay = don.Homestay == null ? "" : don.Homestay.TenHomestay,
                NgayNhanPhong = don.NgayNhanPhong,
                NgayTraPhong = don.NgayTraPhong,
                SoDem = (don.NgayTraPhong.Date - don.NgayNhanPhong.Date).Days,
                TienGoc = don.TongTien + don.SoTienGiam,
                TienGiam = don.SoTienGiam,
                MaCode = don.MaGiamGia == null ? "" : don.MaGiamGia.MaCode,
                TongTien = don.TongTien,
                DaThu = daThu,
                ConLai = daHuy || hoan ? 0 : Math.Max(0, don.TongTien - daThu),
                PhuongThuc = t.PhuongThuc,
                TrangThai = trangThai,
                Ngay = ngayThu ?? don.NgayDat,

                // Cùng điều kiện với QuanTriDonService.XacNhan và GhiNhanDaThanhToan
                CoTheNhanCoc = don.TrangThai == MaTrangThai.DonChoXacNhan
                    && t.PhuongThuc == MaTrangThai.PhuongThucQr
                    && !coCho,
                CoTheThuNot = (don.TrangThai == MaTrangThai.DonDaXacNhan
                        || don.TrangThai == MaTrangThai.DonDaHoanThanh)
                    && !traDu && !hoan && !coCho
                    && homNay.Date >= don.NgayNhanPhong.Date
            };
        }

        private static bool Chua(string nguon, string can)
        {
            return nguon != null && nguon.IndexOf(can, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
