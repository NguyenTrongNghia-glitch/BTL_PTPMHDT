using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class QuanTriHomestayRepository : IQuanTriHomestayRepository
    {
        private readonly Infrastructure.Data.DbContext _db;
        public QuanTriHomestayRepository(Infrastructure.Data.DbContext db) { _db = db; }

        public List<Homestay> LayTatCa()
        {
            return _db.Homestays.Include(x => x.LoaiHomestay).Include(x => x.HinhAnhs)
                .AsNoTracking().OrderByDescending(x => x.MaHomestay).ToList();
        }

        public List<LoaiHomestay> LayLoai() { return _db.LoaiHomestays.ToList(); }

        public List<TienNghi> LayTienNghi()
        {
            return _db.TienNghis.AsNoTracking().OrderBy(x => x.TenTienNghi).ToList();
        }

        public Homestay Lay(int ma)
        {
            return _db.Homestays.Include(x => x.HinhAnhs).Include(x => x.HomestayTienNghis).AsNoTracking()
                .FirstOrDefault(x => x.MaHomestay == ma);
        }

        public void Luu(Homestay h, string link, byte[] duLieu, string loaiNoiDung, List<int> tienNghi)
        {
            using (var tran = _db.Database.BeginTransaction())
            {
                if (h.MaHomestay == 0) _db.Homestays.Add(h);
                else _db.Entry(_db.Homestays.Find(h.MaHomestay)).CurrentValues.SetValues(h);
                _db.SaveChanges();

                // Thay toàn bộ tiện nghi bằng danh sách vừa chọn
                _db.Homestay_TienNghis.RemoveRange(
                    _db.Homestay_TienNghis.Where(x => x.MaHomestay == h.MaHomestay).ToList());
                _db.SaveChanges();
                _db.Homestay_TienNghis.AddRange(tienNghi.Select(
                    ma => new Homestay_TienNghi { MaHomestay = h.MaHomestay, MaTienNghi = ma }));
                _db.SaveChanges();

                if (link != null || duLieu != null)
                {
                    var anh = _db.HinhAnhs.Where(x => x.MaHomestay == h.MaHomestay)
                        .OrderByDescending(x => x.AnhDaiDien).FirstOrDefault();
                    if (anh == null)
                        anh = _db.HinhAnhs.Add(new HinhAnh { MaHomestay = h.MaHomestay, DuongDanAnh = "-" });
                    anh.AnhDaiDien = true;
                    _db.SaveChanges();

                    var cu = _db.HinhAnhDuLieus.Find(anh.MaHinhAnh);
                    if (cu != null) _db.HinhAnhDuLieus.Remove(cu);
                    _db.SaveChanges();

                    if (duLieu != null)
                    {
                        _db.HinhAnhDuLieus.Add(new HinhAnhDuLieu
                        { MaHinhAnh = anh.MaHinhAnh, DuLieu = duLieu, LoaiNoiDung = loaiNoiDung });
                        // v đổi theo mỗi lần lưu để trình duyệt tải ảnh mới
                        link = "~/Anh.ashx?id=" + anh.MaHinhAnh + "&v=" + System.DateTime.Now.Ticks;
                    }
                    anh.DuongDanAnh = link;
                    _db.SaveChanges();
                }
                tran.Commit();
            }
        }

        public bool CoDonDat(int ma) { return _db.DonDatPhongs.Any(x => x.MaHomestay == ma); }

        public void Xoa(int ma)
        {
            var h = _db.Homestays.Find(ma);
            if (h == null) return;
            var anh = _db.HinhAnhs.Where(x => x.MaHomestay == ma).ToList();
            var ids = anh.Select(x => x.MaHinhAnh).ToList();
            _db.HinhAnhDuLieus.RemoveRange(_db.HinhAnhDuLieus.Where(x => ids.Contains(x.MaHinhAnh)).ToList());
            _db.SaveChanges();
            _db.HinhAnhs.RemoveRange(anh);
            _db.Homestay_TienNghis.RemoveRange(_db.Homestay_TienNghis.Where(x => x.MaHomestay == ma).ToList());
            _db.DanhGias.RemoveRange(_db.DanhGias.Where(x => x.MaHomestay == ma).ToList());
            _db.Homestays.Remove(h);
            _db.SaveChanges();
        }
    }
}
