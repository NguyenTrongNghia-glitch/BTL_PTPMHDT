using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class NguoiDungRepository : INguoiDungRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public NguoiDungRepository(
            Infrastructure.Data.DbContext context)
        {
            _context = context;
        }

        public NguoiDung GetById(int maNguoiDung)
        {
            return _context.NguoiDungs
                .FirstOrDefault(x => x.MaNguoiDung == maNguoiDung);
        }

        public NguoiDung GetByTaiKhoan(string taiKhoan)
        {
            return _context.NguoiDungs.FirstOrDefault(x =>
                x.Email == taiKhoan ||
                x.TenDangNhap == taiKhoan);
        }

        public bool KiemTraEmailTonTai(string email)
        {
            return _context.NguoiDungs.Any(x => x.Email == email);
        }

        public bool KiemTraTenDangNhapTonTai(string tenDangNhap)
        {
            return _context.NguoiDungs.Any(
                x => x.TenDangNhap == tenDangNhap);
        }

        public void Them(NguoiDung nguoiDung)
        {
            _context.NguoiDungs.Add(nguoiDung);
            _context.SaveChanges();
        }

        public void CapNhat(NguoiDung nguoiDung)
        {
            _context.SaveChanges();
        }
    }
}