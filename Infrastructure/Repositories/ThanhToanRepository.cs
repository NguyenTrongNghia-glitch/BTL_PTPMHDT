using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class ThanhToanRepository : IThanhToanRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public ThanhToanRepository(
            Infrastructure.Data.DbContext context)
        {
            _context = context;
        }

        public ThanhToan LayTheoMaDon(int maDonDatPhong)
        {
            return _context.ThanhToans.FirstOrDefault(
                x => x.MaDonDatPhong == maDonDatPhong);
        }

        public DonDatPhong LayDonDatPhongCuaNguoiDung(
            int maDonDatPhong,
            int maNguoiDung)
        {
            return _context.DonDatPhongs.Include(x => x.MaGiamGia).FirstOrDefault(x =>
                x.MaDonDatPhong == maDonDatPhong &&
                x.MaNguoiDung == maNguoiDung);
        }

        public void Them(ThanhToan thanhToan)
        {
            _context.ThanhToans.Add(thanhToan);
            _context.SaveChanges();
        }

        public void CapNhat(ThanhToan thanhToan)
        {
            _context.SaveChanges();
        }
    }
}