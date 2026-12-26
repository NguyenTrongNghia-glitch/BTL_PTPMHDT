using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class DanhGiaRepository : IDanhGiaRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public DanhGiaRepository(Infrastructure.Data.DbContext context)
        {
            _context = context;
        }

        public List<DanhGia> LayTheoHomestay(int maHomestay)
        {
            return _context.DanhGias
                .Include(x => x.NguoiDung)
                .Where(x => x.MaHomestay == maHomestay)
                .OrderByDescending(x => x.NgayDanhGia)
                .AsNoTracking()
                .ToList();
        }

        public DanhGia LayCuaNguoiDung(int maNguoiDung, int maHomestay)
        {
            return _context.DanhGias.FirstOrDefault(x =>
                x.MaNguoiDung == maNguoiDung
                && x.MaHomestay == maHomestay);
        }

        // Đã ở xong: đơn đã được xác nhận và đã đến ngày trả phòng
        public bool DaTungLuuTru(int maNguoiDung, int maHomestay)
        {
            DateTime homNay = DateTime.Today;

            return _context.DonDatPhongs.Any(x =>
                x.MaNguoiDung == maNguoiDung
                && x.MaHomestay == maHomestay
                && x.NgayTraPhong <= homNay
                && x.TrangThai != "Chờ xác nhận"
                && x.TrangThai != "Đã hủy"
                && x.TrangThai != "Đã từ chối");
        }

        public void Them(DanhGia danhGia)
        {
            _context.DanhGias.Add(danhGia);
            _context.SaveChanges();
        }

        public void LuuThayDoi()
        {
            _context.SaveChanges();
        }
    }
}
