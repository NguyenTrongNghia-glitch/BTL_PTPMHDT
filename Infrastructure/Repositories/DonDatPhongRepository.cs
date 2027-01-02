using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Application.Interfaces.Repositories;
using Application.Services;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class DonDatPhongRepository : IDonDatPhongRepository
    {
        private readonly Infrastructure.Data.DbContext _context;

        public DonDatPhongRepository(Infrastructure.Data.DbContext context)
        {
            _context = context;
        }

        public bool KiemTraPhongDaDuocDat(
            int maHomestay,
            DateTime ngayNhan,
            DateTime ngayTra)
        {
            // Ngày Admin khóa phòng cũng tính là đã bận
            return _context.DonDatPhongs.Any(x =>
                x.MaHomestay == maHomestay
                && x.NgayNhanPhong < ngayTra
                && x.NgayTraPhong > ngayNhan
                && x.TrangThai != "Đã hủy"
                && x.TrangThai != "Đã từ chối")
                || _context.KhoaPhongs.Any(x =>
                    x.MaHomestay == maHomestay
                    && x.TuNgay < ngayTra
                    && x.DenNgay > ngayNhan);
        }

        // Kiểm tra lại trong transaction Serializable trước khi ghi
        // để tránh hai request cùng tạo đơn cho một khoảng ngày.
        public bool ThemNeuConTrongLich(DonDatPhong donDatPhong)
        {
            using (var transaction =
                _context.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                bool daDuocDat = KiemTraPhongDaDuocDat(
                    donDatPhong.MaHomestay,
                    donDatPhong.NgayNhanPhong,
                    donDatPhong.NgayTraPhong);

                if (daDuocDat)
                {
                    transaction.Rollback();
                    return false;
                }

                _context.DonDatPhongs.Add(donDatPhong);
                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
        }

        // Serializable: hai người không thể cùng lấy lượt cuối của một mã
        public string ThemCoMaGiam(DonDatPhong don, string maCode)
        {
            try
            {
                using (var transaction =
                    _context.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    if (KiemTraPhongDaDuocDat(don.MaHomestay, don.NgayNhanPhong, don.NgayTraPhong))
                        return "Homestay đã có người đặt hoặc tạm khóa trong khoảng thời gian này.";

                    MaGiamGia ma = _context.MaGiamGias.FirstOrDefault(x => x.MaCode == maCode);

                    List<DonDatPhong> donDungMa = ma == null
                        ? new List<DonDatPhong>()
                        : _context.DonDatPhongs.Where(x => x.MaGiam == ma.MaGiam).AsNoTracking().ToList();

                    string loi = QuyTacMaGiam.KiemTra(
                        ma, donDungMa, don.MaNguoiDung, don.TongTien, DateTime.Today);

                    if (loi != null)
                        return loi;

                    don.MaGiam = ma.MaGiam;
                    don.SoTienGiam = QuyTacMaGiam.TinhGiam(ma, don.TongTien);
                    don.TongTien -= don.SoTienGiam;

                    _context.DonDatPhongs.Add(don);
                    _context.SaveChanges();
                    transaction.Commit();
                    return null;
                }
            }
            catch (Exception)
            {
                // Thường là do hai yêu cầu đặt cùng lúc (deadlock)
                return "Chưa đặt được phòng, vui lòng thử lại.";
            }
        }

        public void Them(DonDatPhong donDatPhong)
        {
            _context.DonDatPhongs.Add(donDatPhong);
            _context.SaveChanges();
        }

        public List<DonDatPhong> LayTheoNguoiDung(int maNguoiDung)
        {
            return _context.DonDatPhongs
                .Include(x => x.Homestay)
                .Include(x => x.ThanhToan)
                .Include(x => x.YeuCauHuys)
                .Where(x => x.MaNguoiDung == maNguoiDung)
                .OrderByDescending(x => x.NgayDat)
                .AsNoTracking()
                .ToList();
        }

        public DonDatPhong LayCuaNguoiDung(
            int maDonDatPhong,
            int maNguoiDung)
        {
            return _context.DonDatPhongs
                .Include(x => x.ThanhToan)
                .Include(x => x.YeuCauHuys)
                .FirstOrDefault(x =>
                    x.MaDonDatPhong == maDonDatPhong &&
                    x.MaNguoiDung == maNguoiDung);
        }

        public void LuuThayDoi()
        {
            _context.SaveChanges();
        }
    }
}