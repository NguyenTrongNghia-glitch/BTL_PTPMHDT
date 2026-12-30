
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class HomestayRepository : IHomestayRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public HomestayRepository(
            Infrastructure.Data.DbContext context)
        {
            _context = context;
        }

        public List<Homestay> GetAll()
        {
            return _context.Homestays
                .Include(x => x.LoaiHomestay)
                .Include(x => x.HinhAnhs)
                .AsNoTracking()
                .ToList();
        }

        public Homestay GetById(int maHomestay)
        {
            return _context.Homestays
                .Include(x => x.LoaiHomestay)
                .Include(x => x.HinhAnhs)
                .Include(x => x.HomestayTienNghis.Select(t => t.TienNghi))
                .FirstOrDefault(x =>
                    x.MaHomestay == maHomestay);
        }

        public List<LoaiHomestay> GetLoaiHomestays()
        {
            return _context.LoaiHomestays
                .AsNoTracking()
                .OrderBy(x => x.MaLoai)
                .ToList();
        }
    }
}
