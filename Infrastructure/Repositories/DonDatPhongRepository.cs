using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class DonDatPhongRepository : IDonDatPhongRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public DonDatPhongRepository(Infrastructure.Data.DbContext context)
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

        // Kiểm tra lại trong transaction Serializable trước khi ghi
        // để tránh hai request cùng tạo đơn cho một khoảng ngày.
        public bool ThemNeuConTrongLich(DonDatPhong donDatPhong)
        {
            using (var transaction =
                _context.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                bool daDuocDat = _context.DonDatPhongs.Any(x =>
                    x.MaHomestay == donDatPhong.MaHomestay
                    && x.NgayNhanPhong < donDatPhong.NgayTraPhong
                    && x.NgayTraPhong > donDatPhong.NgayNhanPhong
                    && x.TrangThai != "Đã hủy"
                    && x.TrangThai != "Đã từ chối");

                if (daDuocDat)
                {
                    transaction.Rollback();
                    return false;
                }

                _context.DonDatPhongs.Add(donDatPhong);
                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
        }

        public void Them(DonDatPhong donDatPhong)
        {
            _context.DonDatPhongs.Add(donDatPhong);
            _context.SaveChanges();
        }

        public List<DonDatPhong> LayTheoNguoiDung(int maNguoiDung)
        {
            return _context.DonDatPhongs
                .Include(x => x.Homestay)
                .Include(x => x.ThanhToan)
                .Include(x => x.YeuCauHuys)
                .Where(x => x.MaNguoiDung == maNguoiDung)
                .OrderByDescending(x => x.NgayDat)
                .AsNoTracking()
                .ToList();
        }

        public DonDatPhong LayCuaNguoiDung(
            int maDonDatPhong,
            int maNguoiDung)
        {
            return _context.DonDatPhongs
                .Include(x => x.ThanhToan)
                .Include(x => x.YeuCauHuys)
                .FirstOrDefault(x =>
                    x.MaDonDatPhong == maDonDatPhong &&
                    x.MaNguoiDung == maNguoiDung);
        }

        public void LuuThayDoi()
        {
            _context.SaveChanges();
        }
    }
}