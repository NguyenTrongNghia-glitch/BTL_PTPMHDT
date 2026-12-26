
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;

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

        // Lấy toàn bộ Homestay
        public List<Homestay> GetAll()
        {
            return _context.Homestays
                .Include(x => x.LoaiHomestay)
                .Include(x => x.HinhAnhs)
                .AsNoTracking()
                .ToList();
        }

        // Lấy Homestay theo mã
        public Homestay GetById(int maHomestay)
        {
            return _context.Homestays
                .Include(x => x.LoaiHomestay)
                .Include(x => x.HinhAnhs)
                .Include(x => x.HomestayTienNghis)
                .FirstOrDefault(x =>
                    x.MaHomestay == maHomestay);
        }
    }
}
