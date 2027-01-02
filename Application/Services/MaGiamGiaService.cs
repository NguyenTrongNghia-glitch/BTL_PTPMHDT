using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Application.Constants;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Services
{
    public static class QuyTacMaGiam
    {
        public const string PhanTram = "PhanTram";
        public const string SoTien = "SoTien";

        // Đơn còn giữ lượt: chưa bị hủy/từ chối, hoặc khách không đến
        public static bool DangGiuLuot(DonDatPhong don)
        {
            if (don.TrangThai == MaTrangThai.DonDaTuChoi)
                return false;

            return don.TrangThai != MaTrangThai.DonDaHuy
                || (don.GhiChu ?? "").StartsWith("[Khách không đến]", StringComparison.Ordinal);
        }

        public static decimal TinhGiam(MaGiamGia ma, decimal tongTien)
        {
            decimal giam = ma.Loai == PhanTram
                ? Math.Round(tongTien * ma.MucGiam / 100, 0, MidpointRounding.AwayFromZero)
                : ma.MucGiam;

            if (ma.Loai == PhanTram && ma.GiamToiDa.HasValue)
                giam = Math.Min(giam, ma.GiamToiDa.Value);

            return Math.Max(0, Math.Min(giam, tongTien));
        }

        // Trả về null nếu dùng được, ngược lại là lý do
        public static string KiemTra(
            MaGiamGia ma,
            List<DonDatPhong> donDungMa,
            int maNguoiDung,
            decimal tongTien,
            DateTime homNay)
        {
            if (ma == null)
                return "Mã giảm giá không tồn tại.";
            if (!ma.TrangThai)
                return "Mã giảm giá đang tạm tắt.";
            if (homNay.Date < ma.NgayBatDau.Date)
                return "Mã này áp dụng từ ngày " + ma.NgayBatDau.ToString("dd/MM/yyyy") + ".";
            if (homNay.Date > ma.NgayKetThuc.Date)
                return "Mã giảm giá đã hết hạn.";

            List<DonDatPhong> giuLuot = donDungMa.Where(DangGiuLuot).ToList();

            if (giuLuot.Count >= ma.SoLuot)
                return "Mã giảm giá đã hết lượt sử dụng.";
            if (maNguoiDung > 0 && giuLuot.Any(x => x.MaNguoiDung == maNguoiDung))
                return "Bạn đã dùng mã này rồi.";
            if (tongTien < ma.DonToiThieu)
                return "Đơn chưa đạt mức tối thiểu " + ma.DonToiThieu.ToString("N0") + " đ.";

            return null;
        }

        public static string ChuanHoa(string code)
        {
            return (code ?? "").Trim().ToUpperInvariant();
        }
    }

    public class MaGiamGiaDong
    {
        public MaGiamGia Ma { get; set; }
        public int ConLai { get; set; }
        public bool DaCoDon { get; set; }
    }

    public class MaGiamGiaService
    {
        private readonly IMaGiamGiaRepository _repo;

        public MaGiamGiaService(IMaGiamGiaRepository repo)
        {
            _repo = repo;
        }

        public List<MaGiamGiaDong> LayDanhSach()
        {
            return _repo.LayTatCa().Select(m =>
            {
                List<DonDatPhong> don = _repo.LayDonDungMa(m.MaGiam);

                return new MaGiamGiaDong
                {
                    Ma = m,
                    ConLai = Math.Max(0, m.SoLuot - don.Count(QuyTacMaGiam.DangGiuLuot)),
                    DaCoDon = don.Count > 0
                };
            }).ToList();
        }

        public MaGiamGia Lay(int maGiam)
        {
            return _repo.Lay(maGiam);
        }

        // Xem trước số tiền giảm. Lúc đặt phòng sẽ kiểm tra lại lần nữa
        public string XemTruoc(string code, int maNguoiDung, decimal tongTien, out decimal giam)
        {
            giam = 0;
            MaGiamGia ma = _repo.LayTheoCode(QuyTacMaGiam.ChuanHoa(code));

            string loi = QuyTacMaGiam.KiemTra(
                ma,
                ma == null ? new List<DonDatPhong>() : _repo.LayDonDungMa(ma.MaGiam),
                maNguoiDung,
                tongTien,
                DateTime.Today);

            if (loi == null)
                giam = QuyTacMaGiam.TinhGiam(ma, tongTien);

            return loi;
        }

        // Thêm mới khi MaGiam = 0. Trả về null nếu thành công
        public string Luu(MaGiamGia moi)
        {
            moi.MaCode = QuyTacMaGiam.ChuanHoa(moi.MaCode);

            if (!Regex.IsMatch(moi.MaCode, "^[A-Z0-9_-]{3,30}$"))
                return "Mã gồm 3-30 ký tự: chữ không dấu, số, gạch ngang.";
            if (moi.Loai != QuyTacMaGiam.PhanTram && moi.Loai != QuyTacMaGiam.SoTien)
                return "Loại mã không hợp lệ.";
            if (moi.MucGiam <= 0 || (moi.Loai == QuyTacMaGiam.PhanTram && moi.MucGiam >= 100))
                return "Mức giảm phải lớn hơn 0 (phần trăm phải nhỏ hơn 100).";
            if (moi.DonToiThieu < 0 || (moi.GiamToiDa.HasValue && moi.GiamToiDa.Value <= 0))
                return "Giảm tối đa và đơn tối thiểu không hợp lệ.";
            if (moi.Loai == QuyTacMaGiam.SoTien && moi.DonToiThieu <= moi.MucGiam)
                return "Đơn tối thiểu phải lớn hơn số tiền giảm.";
            if (moi.NgayKetThuc.Date < moi.NgayBatDau.Date)
                return "Ngày kết thúc phải từ ngày bắt đầu trở đi.";
            if (moi.SoLuot < 0)
                return "Số lượt không được âm.";

            MaGiamGia trung = _repo.LayTheoCode(moi.MaCode);
            if (trung != null && trung.MaGiam != moi.MaGiam)
                return "Mã này đã tồn tại.";

            if (moi.Loai == QuyTacMaGiam.SoTien)
                moi.GiamToiDa = null;

            if (moi.MaGiam == 0)
            {
                moi.TrangThai = true;
                _repo.Them(moi);
                return null;
            }

            MaGiamGia cu = _repo.Lay(moi.MaGiam);
            if (cu == null)
                return "Không tìm thấy mã.";

            cu.MaCode = moi.MaCode;
            cu.Loai = moi.Loai;
            cu.MucGiam = moi.MucGiam;
            cu.GiamToiDa = moi.GiamToiDa;
            cu.DonToiThieu = moi.DonToiThieu;
            cu.NgayBatDau = moi.NgayBatDau;
            cu.NgayKetThuc = moi.NgayKetThuc;
            cu.SoLuot = moi.SoLuot;
            _repo.LuuThayDoi();
            return null;
        }

        public string BatTat(int maGiam)
        {
            MaGiamGia ma = _repo.Lay(maGiam);
            if (ma == null)
                return "Không tìm thấy mã.";

            ma.TrangThai = !ma.TrangThai;
            _repo.LuuThayDoi();
            return (ma.TrangThai ? "Đã bật mã " : "Đã tắt mã ") + ma.MaCode + ".";
        }

        public string Xoa(int maGiam)
        {
            MaGiamGia ma = _repo.Lay(maGiam);
            if (ma == null)
                return "Không tìm thấy mã.";
            if (_repo.LayDonDungMa(maGiam).Count > 0)
                return "Mã đã có đơn sử dụng nên không xóa được, chỉ tắt.";

            _repo.Xoa(ma);
            return "Đã xóa mã.";
        }
    }
}
