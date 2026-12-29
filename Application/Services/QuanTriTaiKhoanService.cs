using System;
using System.Collections.Generic;
using System.Linq;
using Application.Constants;
using Application.DTOs.Admin;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Services
{
    // Admin chỉ được khóa, mở khóa và xóa tài khoản khách hàng, không được sửa thông tin
    public class QuanTriTaiKhoanService
    {
        private readonly IQuanTriTaiKhoanRepository _repository;

        public QuanTriTaiKhoanService(IQuanTriTaiKhoanRepository repository)
        {
            _repository = repository;
        }

        public List<TaiKhoanAdminDto> LayDanhSach()
        {
            return _repository.LayTatCa()
                .OrderByDescending(x => x.NgayTao)
                .Select(ChuyenSangDto)
                .ToList();
        }

        // trangThai = false là khóa (ẩn), true là mở khóa (hiện)
        public string DatTrangThai(int maAdmin, int maNguoiDung, bool trangThai)
        {
            NguoiDung nguoiDung = _repository.Lay(maNguoiDung);
            string loi = KiemTraQuyen(maAdmin, nguoiDung);

            if (loi != null)
                return loi;

            nguoiDung.TrangThai = trangThai;
            _repository.LuuThayDoi();

            return (trangThai ? "Đã mở khóa tài khoản " : "Đã khóa tài khoản ")
                + nguoiDung.HoTen + ".";
        }

        public string Xoa(int maAdmin, int maNguoiDung)
        {
            NguoiDung nguoiDung = _repository.Lay(maNguoiDung);
            string loi = KiemTraQuyen(maAdmin, nguoiDung);

            if (loi != null)
                return loi;

            if (_repository.CoDonDat(maNguoiDung))
                return "Tài khoản đã có đơn đặt phòng nên không thể xóa. Hãy dùng Khóa tài khoản.";

            string hoTen = nguoiDung.HoTen;
            _repository.Xoa(nguoiDung);

            return "Đã xóa tài khoản " + hoTen + ".";
        }

        private static string KiemTraQuyen(int maAdmin, NguoiDung nguoiDung)
        {
            if (nguoiDung == null)
                return "Không tìm thấy tài khoản.";

            if (nguoiDung.MaNguoiDung == maAdmin || LaAdmin(nguoiDung))
                return "Không thể khóa hoặc xóa tài khoản quản trị.";

            return null;
        }

        private static bool LaAdmin(NguoiDung nguoiDung)
        {
            return string.Equals(nguoiDung.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        private static TaiKhoanAdminDto ChuyenSangDto(NguoiDung x)
        {
            bool laAdmin = LaAdmin(x);
            List<DonDatPhong> don = x.DonDatPhongs.OrderByDescending(d => d.NgayDat).ToList();

            return new TaiKhoanAdminDto
            {
                MaNguoiDung = x.MaNguoiDung,
                HoTen = x.HoTen,
                TenDangNhap = x.TenDangNhap,
                Email = x.Email,
                SoDienThoai = x.SoDienThoai,
                DiaChi = x.DiaChi,
                VaiTro = x.VaiTro,
                TrangThai = x.TrangThai,
                NgayTao = x.NgayTao.ToString("dd'/'MM'/'yyyy"),
                SoDonHuy = don.Count(d => d.TrangThai == MaTrangThai.DonDaHuy),
                // Cùng cách tính với trang Doanh thu: tiền thực thu, bỏ khoản đã hoàn
                DaThanhToan = DoanhThuService.LayKhoanThu(don).Sum(k => k.SoTien),
                DuocKhoa = !laAdmin,
                DuocXoa = !laAdmin && don.Count == 0,
                Don = don.Select(d => new DonCuaKhachDto
                {
                    Ma = d.MaDonDatPhong,
                    Homestay = d.Homestay == null ? "" : d.Homestay.TenHomestay,
                    Nhan = d.NgayNhanPhong.ToString("dd'/'MM'/'yyyy"),
                    Tra = d.NgayTraPhong.ToString("dd'/'MM'/'yyyy"),
                    TongTien = d.TongTien,
                    TrangThai = d.TrangThai
                }).ToList()
            };
        }
    }
}
