using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Application.Constants;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class LichPhongRepository : ILichPhongRepository
    {
        private readonly Infrastructure.Data.DbContext _db;

        public LichPhongRepository(Infrastructure.Data.DbContext db)
        {
            _db = db;
        }

        public List<Homestay> LayHomestay()
        {
            return _db.Homestays.Include(x => x.LoaiHomestay).AsNoTracking().ToList();
        }

        public List<DonDatPhong> LayDon(DateTime tu, DateTime den)
        {
            return _db.DonDatPhongs.Include(x => x.NguoiDung).AsNoTracking()
                .Where(x => x.NgayNhanPhong < den && x.NgayTraPhong > tu
                    && x.TrangThai != MaTrangThai.DonDaHuy
                    && x.TrangThai != MaTrangThai.DonDaTuChoi)
                .ToList();
        }

        public List<KhoaPhong> LayKhoa(DateTime tu, DateTime den)
        {
            return _db.KhoaPhongs.AsNoTracking()
                .Where(x => x.TuNgay < den && x.DenNgay > tu)
                .ToList();
        }

        // Serializable: khách không thể đặt chen vào lúc Admin đang khóa
        public bool ThemKhoaNeuConTrong(KhoaPhong khoa)
        {
            using (var tran = _db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                bool ban = new DonDatPhongRepository(_db)
                    .KiemTraPhongDaDuocDat(khoa.MaHomestay, khoa.TuNgay, khoa.DenNgay);

                if (ban)
                    return false;

                _db.KhoaPhongs.Add(khoa);
                _db.SaveChanges();
                tran.Commit();
                return true;
            }
        }

        public bool XoaKhoa(int maKhoa)
        {
            KhoaPhong khoa = _db.KhoaPhongs.Find(maKhoa);
            if (khoa == null)
                return false;

            _db.KhoaPhongs.Remove(khoa);
            _db.SaveChanges();
            return true;
        }
    }
}
