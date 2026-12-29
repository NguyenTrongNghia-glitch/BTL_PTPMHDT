using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class QuanTriTaiKhoanRepository : IQuanTriTaiKhoanRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public QuanTriTaiKhoanRepository(Infrastructure.Data.DbContext context)
        {
            _context = context;
        }

        public List<NguoiDung> LayTatCa()
        {
            return _context.NguoiDungs
                .Include(x => x.DonDatPhongs.Select(d => d.Homestay))
                .Include(x => x.DonDatPhongs.Select(d => d.ThanhToan))
                .AsNoTracking()
                .ToList();
        }

        public NguoiDung Lay(int maNguoiDung)
        {
            return _context.NguoiDungs.Find(maNguoiDung);
        }

        public bool CoDonDat(int maNguoiDung)
        {
            return _context.DonDatPhongs.Any(x => x.MaNguoiDung == maNguoiDung);
        }

        // Xóa đánh giá trước rồi mới xóa tài khoản, lưu trong cùng một lần
        public void Xoa(NguoiDung nguoiDung)
        {
            _context.DanhGias.RemoveRange(
                _context.DanhGias.Where(x => x.MaNguoiDung == nguoiDung.MaNguoiDung));
            _context.NguoiDungs.Remove(nguoiDung);
            _context.SaveChanges();
        }

        public void LuuThayDoi()
        {
            _context.SaveChanges();
        }
    }
}
