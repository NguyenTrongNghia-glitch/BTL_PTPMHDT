using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Application.Constants;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class QuanTriDonRepository : IQuanTriDonRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public QuanTriDonRepository(
            Infrastructure.Data.DbContext context)
        {
            _context = context;
        }

        // Danh sách chỉ đọc nên không cần theo dõi thay đổi
        public List<DonDatPhong> LayTatCaDon()
        {
            return _context.DonDatPhongs
                .Include(x => x.NguoiDung)
                .Include(x => x.Homestay)
                .Include(x => x.ThanhToan)
                .Include(x => x.MaGiamGia)
                .Include(x => x.YeuCauHuys)
                .AsNoTracking()
                .ToList();
        }

        // Có theo dõi thay đổi vì service sẽ cập nhật đơn này
        public DonDatPhong LayDonTheoMa(int maDon)
        {
            return _context.DonDatPhongs
                .Include(x => x.NguoiDung)
                .Include(x => x.Homestay)
                .Include(x => x.ThanhToan)
                .Include(x => x.MaGiamGia)
                .Include(x => x.YeuCauHuys)
                .FirstOrDefault(x => x.MaDonDatPhong == maDon);
        }

        public List<YeuCauHuy> LayYeuCauHuyChoDuyet()
        {
            return _context.YeuCauHuys
                .Include("DonDatPhong.NguoiDung")
                .Include("DonDatPhong.Homestay")
                .Include("DonDatPhong.ThanhToan")
                .Where(x => x.TrangThai == MaTrangThai.YeuCauChoDuyet)
                .OrderBy(x => x.NgayYeuCau)
                .AsNoTracking()
                .ToList();
        }

        public YeuCauHuy LayYeuCauHuyTheoMa(int maYeuCau)
        {
            return _context.YeuCauHuys
                .Include("DonDatPhong.NguoiDung")
                .Include("DonDatPhong.Homestay")
                .Include("DonDatPhong.ThanhToan")
                .FirstOrDefault(x => x.MaYeuCauHuy == maYeuCau);
        }

        public void LuuThayDoi()
        {
            _context.SaveChanges();
        }
    }
}
