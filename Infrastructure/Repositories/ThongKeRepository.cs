using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class ThongKeRepository : IThongKeRepository
    {
        private readonly Infrastructure.Data.DbContext _db;
        public ThongKeRepository(Infrastructure.Data.DbContext db) { _db = db; }

        public List<DonDatPhong> LayDon()
        {
            return _db.DonDatPhongs.Include(x => x.NguoiDung).Include(x => x.Homestay)
                .Include(x => x.ThanhToan).AsNoTracking().ToList();
        }

        public List<YeuCauHuy> LayYeuCauTheoTrangThai(string trangThai)
        {
            return _db.YeuCauHuys.Include(x => x.DonDatPhong.NguoiDung).AsNoTracking()
                .Where(x => x.TrangThai == trangThai).OrderBy(x => x.NgayYeuCau).ToList();
        }

        public List<Homestay> LayHomestay() { return _db.Homestays.AsNoTracking().ToList(); }
    }
}
