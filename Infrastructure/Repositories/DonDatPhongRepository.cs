
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class DonDatPhongRepository : IDonDatPhongRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public DonDatPhongRepository(
            Infrastructure.Data.DbContext context)
        {
            _context = context;
        }

        public bool KiemTraPhongDaDuocDat(
            int maHomestay,
            DateTime ngayNhan,
            DateTime ngayTra)
        {
            return _context.DonDatPhongs.Any(x =>
                x.MaHomestay == maHomestay
                && x.NgayNhanPhong < ngayTra
                && x.NgayTraPhong > ngayNhan
                && x.TrangThai != "Đã hủy"
                && x.TrangThai != "Đã từ chối");
        }

        public void Them(DonDatPhong donDatPhong)
        {
            _context.DonDatPhongs.Add(donDatPhong);
            _context.SaveChanges();
        }

        // Lấy lịch sử đặt phòng của một người dùng
        public List<DonDatPhong> LayTheoNguoiDung(int maNguoiDung)
        {
            return _context.DonDatPhongs
                .Include(x => x.Homestay)
                .Include(x => x.ThanhToan)
                .Where(x => x.MaNguoiDung == maNguoiDung)
                .OrderByDescending(x => x.NgayDat)
                .AsNoTracking()
                .ToList();
        }
    }
}
