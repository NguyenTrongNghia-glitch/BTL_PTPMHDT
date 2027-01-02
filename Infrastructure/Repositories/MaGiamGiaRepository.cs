using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class MaGiamGiaRepository : IMaGiamGiaRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public MaGiamGiaRepository(Infrastructure.Data.DbContext context)
        {
            _context = context;
        }

        public List<MaGiamGia> LayTatCa()
        {
            return _context.MaGiamGias.OrderByDescending(x => x.MaGiam).ToList();
        }

        public MaGiamGia Lay(int maGiam)
        {
            return _context.MaGiamGias.Find(maGiam);
        }

        public MaGiamGia LayTheoCode(string code)
        {
            return _context.MaGiamGias.FirstOrDefault(x => x.MaCode == code);
        }

        public List<DonDatPhong> LayDonDungMa(int maGiam)
        {
            return _context.DonDatPhongs
                .Where(x => x.MaGiam == maGiam)
                .AsNoTracking()
                .ToList();
        }

        public void Them(MaGiamGia ma)
        {
            _context.MaGiamGias.Add(ma);
            _context.SaveChanges();
        }

        public void Xoa(MaGiamGia ma)
        {
            _context.MaGiamGias.Remove(ma);
            _context.SaveChanges();
        }

        public void LuuThayDoi()
        {
            _context.SaveChanges();
        }
    }
}
