using System;
using System.Collections.Generic;
using System.Linq;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Services
{
    public class BoLocLichPhong
    {
        public string TuKhoa { get; set; }
        public int MaLoai { get; set; }          // 0 = mọi loại
        public string KhuVuc { get; set; }
        public DateTime? TrongTu { get; set; }   // ngày nhận muốn tìm
        public DateTime? TrongDen { get; set; }  // ngày trả muốn tìm
    }

    public class LichPhongService
    {
        private readonly ILichPhongRepository _repo;

        public LichPhongService(ILichPhongRepository repo)
        {
            _repo = repo;
        }

        public List<Homestay> LayHomestay()
        {
            return _repo.LayHomestay();
        }

        public List<DonDatPhong> LayDon(DateTime tu, DateTime den)
        {
            return _repo.LayDon(tu.Date, den.Date);
        }

        public List<KhoaPhong> LayKhoa(DateTime tu, DateTime den)
        {
            return _repo.LayKhoa(tu.Date, den.Date);
        }

        public List<Homestay> Loc(IEnumerable<Homestay> ds, BoLocLichPhong loc)
        {
            string khoa = (loc.TuKhoa ?? "").Trim();

            if (khoa.Length > 0)
                ds = ds.Where(x => Chua(x.TenHomestay, khoa) || Chua(x.MoTa, khoa)
                    || Chua(x.DiaChi, khoa) || Chua(x.KhuVuc, khoa));
            if (loc.MaLoai > 0)
                ds = ds.Where(x => x.MaLoai == loc.MaLoai);
            if (!string.IsNullOrEmpty(loc.KhuVuc))
                ds = ds.Where(x => x.KhuVuc == loc.KhuVuc);

            // Tìm phòng còn trống trong cả khoảng ngày; chỉ nhập một đầu thì tính 1 đêm
            if (loc.TrongTu.HasValue || loc.TrongDen.HasValue)
            {
                DateTime tu = (loc.TrongTu ?? loc.TrongDen.Value.AddDays(-1)).Date;
                DateTime den = loc.TrongDen.HasValue && loc.TrongDen.Value.Date > tu
                    ? loc.TrongDen.Value.Date
                    : tu.AddDays(1);

                var ban = new HashSet<int>(_repo.LayDon(tu, den).Select(x => x.MaHomestay)
                    .Concat(_repo.LayKhoa(tu, den).Select(x => x.MaHomestay)));

                ds = ds.Where(x => x.TrangThai && !ban.Contains(x.MaHomestay));
            }

            return ds.OrderBy(x => x.TenHomestay).ToList();
        }

        // ngayCuoi là ngày cuối cùng bị khóa. Trả về null nếu khóa được
        public string Khoa(int maHomestay, DateTime ngayDau, DateTime ngayCuoi, string lyDo, DateTime homNay)
        {
            lyDo = (lyDo ?? "").Trim();

            if (ngayDau.Date < homNay.Date)
                return "Không khóa được ngày đã qua.";
            if (ngayCuoi.Date < ngayDau.Date)
                return "Ngày cuối phải từ ngày đầu trở đi.";
            if ((ngayCuoi.Date - ngayDau.Date).Days >= 365)
                return "Mỗi lần chỉ khóa tối đa 365 ngày.";
            if (lyDo.Length == 0 || lyDo.Length > 255)
                return "Vui lòng nhập lý do (tối đa 255 ký tự).";

            bool duoc = _repo.ThemKhoaNeuConTrong(new KhoaPhong
            {
                MaHomestay = maHomestay,
                TuNgay = ngayDau.Date,
                DenNgay = ngayCuoi.Date.AddDays(1),
                LyDo = lyDo,
                NgayTao = DateTime.Now
            });

            return duoc ? null : "Khoảng ngày này đã có đơn đặt phòng hoặc đã khóa.";
        }

        public string MoKhoa(int maKhoa)
        {
            return _repo.XoaKhoa(maKhoa) ? "Đã mở khóa." : "Khoảng khóa này không còn tồn tại.";
        }

        private static bool Chua(string nguon, string can)
        {
            return nguon != null && nguon.IndexOf(can, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }
    }
}
