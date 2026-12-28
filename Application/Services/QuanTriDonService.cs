using System;
using System.Collections.Generic;
using System.Linq;
using Application.Constants;
using Application.DTOs.Admin;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class QuanTriDonService : IQuanTriDonService
    {
        private readonly IQuanTriDonRepository _repository;

        public QuanTriDonService(IQuanTriDonRepository repository)
        {
            _repository = repository;
        }

        // Tìm theo mã đơn (có thể gõ #105), tên khách hoặc tên homestay
        public List<DonAdminDto> LayDanhSach(
            string tuKhoa,
            string trangThai,
            DateTime? tuNgay,
            DateTime? denNgay)
        {
            string khoa = (tuKhoa ?? "").Trim().TrimStart('#');

            IEnumerable<DonDatPhong> ds = _repository.LayTatCaDon();

            if (khoa.Length > 0)
            {
                ds = ds.Where(x =>
                    x.MaDonDatPhong.ToString().Contains(khoa)
                    || ChuaChuoi(x.NguoiDung == null ? null : x.NguoiDung.HoTen, khoa)
                    || ChuaChuoi(x.Homestay == null ? null : x.Homestay.TenHomestay, khoa));
            }

            if (!string.IsNullOrEmpty(trangThai))
            {
                ds = ds.Where(x => x.TrangThai == trangThai);
            }

            if (tuNgay.HasValue)
            {
                ds = ds.Where(x => x.NgayDat.Date >= tuNgay.Value.Date);
            }

            if (denNgay.HasValue)
            {
                ds = ds.Where(x => x.NgayDat.Date <= denNgay.Value.Date);
            }

            return ds
                .OrderByDescending(x => x.NgayDat)
                .ThenByDescending(x => x.MaDonDatPhong)
                .Select(ChuyenSangDto)
                .ToList();
        }

        public DonAdminDto LayChiTiet(int maDon)
        {
            DonDatPhong don = _repository.LayDonTheoMa(maDon);

            return don == null ? null : ChuyenSangDto(don);
        }

        // Chỉ xác nhận đơn đang chờ
        public string XacNhan(int maDon)
        {
            DonDatPhong don = _repository.LayDonTheoMa(maDon);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (don.TrangThai != MaTrangThai.DonChoXacNhan)
                return "Chỉ có thể xác nhận đơn đang chờ xác nhận.";

            if (don.YeuCauHuys.Any(x => x.TrangThai == MaTrangThai.YeuCauChoDuyet))
                return "Đơn đang có yêu cầu hủy. Hãy xử lý yêu cầu hủy trước.";

            // Phải có yêu cầu cọc QR của khách thì mới xác nhận được
            ThanhToan thanhToan = don.ThanhToan;

            if (thanhToan == null || thanhToan.PhuongThuc != MaTrangThai.PhuongThucQr)
                return "Khách chưa gửi yêu cầu đặt cọc QR nên chưa thể xác nhận.";

            // Xác nhận đơn đồng nghĩa đã nhận cọc 30%, tiền cọc vào doanh thu ngay
            thanhToan.TienCoc = QuyTacDatCoc.TinhTienCoc(don.TongTien);
            thanhToan.NgayCoc = DateTime.Now;
            don.TrangThai = MaTrangThai.DonDaXacNhan;
            _repository.LuuThayDoi();

            return "Đã nhận cọc và xác nhận đơn.";
        }

        // Chỉ từ chối đơn đang chờ xác nhận. Đơn đã xác nhận thì dùng Hủy đơn
        public string TuChoi(int maDon)
        {
            DonDatPhong don = _repository.LayDonTheoMa(maDon);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (don.TrangThai != MaTrangThai.DonChoXacNhan)
                return "Chỉ có thể từ chối đơn đang chờ xác nhận.";

            don.TrangThai = MaTrangThai.DonDaTuChoi;
            QuyTacHoanTien.TuDongHoanTien(don.ThanhToan);
            _repository.LuuThayDoi();

            return "Đã từ chối đơn.";
        }

        public string DanhDauHoanThanh(int maDon)
        {
            DonDatPhong don = _repository.LayDonTheoMa(maDon);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (don.TrangThai != MaTrangThai.DonDaXacNhan)
                return "Chỉ có thể đánh dấu hoàn thành cho đơn đã xác nhận.";

            if (DateTime.Today < don.NgayTraPhong.Date)
                return "Chỉ hoàn thành được từ ngày trả phòng.";

            if (don.ThanhToan == null
                || don.ThanhToan.TrangThai != MaTrangThai.ThanhToanDaThanhToan)
            {
                return "Khách chưa trả đủ tiền, hãy check-in và thu phần còn lại trước.";
            }

            don.TrangThai = MaTrangThai.DonDaHoanThanh;
            _repository.LuuThayDoi();

            return "Đã đánh dấu đơn hoàn thành.";
        }

        // Khách không đến: đóng đơn để trả lại lịch phòng. Tiền cọc đã thu được giữ lại.
        // Dùng lại trạng thái "Đã hủy" nên không phải đổi database.
        public string KhachKhongDen(int maDon)
        {
            DonDatPhong don = _repository.LayDonTheoMa(maDon);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (don.TrangThai != MaTrangThai.DonDaXacNhan)
                return "Chỉ áp dụng cho đơn đã xác nhận.";

            if (DateTime.Today < don.NgayNhanPhong.Date)
                return "Chưa đến ngày nhận phòng.";

            if (don.ThanhToan != null
                && don.ThanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan)
            {
                return "Khách đã check-in và trả đủ tiền.";
            }

            string ghiChu = ("[Khách không đến] " + don.GhiChu).Trim();
            don.GhiChu = ghiChu.Length > 1000 ? ghiChu.Substring(0, 1000) : ghiChu;
            don.TrangThai = MaTrangThai.DonDaHuy;

            foreach (YeuCauHuy yeuCau in don.YeuCauHuys
                .Where(x => x.TrangThai == MaTrangThai.YeuCauChoDuyet)
                .ToList())
            {
                yeuCau.TrangThai = MaTrangThai.YeuCauDaTuChoi;
                yeuCau.NgayXuLy = DateTime.Now;
            }

            _repository.LuuThayDoi();

            return "Đã đóng đơn vì khách không đến.";
        }

        // Admin chỉ hủy được đơn chưa xác nhận
        public string HuyDon(int maDon)
        {
            DonDatPhong don = _repository.LayDonTheoMa(maDon);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (don.TrangThai != MaTrangThai.DonChoXacNhan)
                return "Đơn đã xác nhận thì không thể hủy.";

            don.TrangThai = MaTrangThai.DonDaHuy;

            // Nếu khách đang có yêu cầu hủy chờ duyệt thì coi như đã được duyệt
            foreach (YeuCauHuy yeuCau in don.YeuCauHuys
                .Where(x => x.TrangThai == MaTrangThai.YeuCauChoDuyet)
                .ToList())
            {
                yeuCau.TrangThai = MaTrangThai.YeuCauDaDuyet;
                yeuCau.NgayXuLy = DateTime.Now;
            }

            bool daHoanTien = QuyTacHoanTien.TuDongHoanTien(don.ThanhToan);

            _repository.LuuThayDoi();

            return daHoanTien
                ? "Đã hủy đơn và tự động hoàn tiền cho khách."
                : "Đã hủy đơn.";
        }

        // Khách check-in: thu phần còn lại (đơn cũ đã hoàn thành mà chưa thu cũng dùng nút này)
        public string GhiNhanDaThanhToan(int maDon)
        {
            DonDatPhong don = _repository.LayDonTheoMa(maDon);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (don.TrangThai != MaTrangThai.DonDaXacNhan
                && don.TrangThai != MaTrangThai.DonDaHoanThanh)
            {
                return "Chỉ thu tiền cho đơn đã xác nhận.";
            }

            if (DateTime.Today < don.NgayNhanPhong.Date)
                return "Chưa đến ngày nhận phòng.";

            if (don.YeuCauHuys.Any(x => x.TrangThai == MaTrangThai.YeuCauChoDuyet))
                return "Đơn đang có yêu cầu hủy. Hãy xử lý yêu cầu hủy trước.";

            ThanhToan thanhToan = LayHoacTaoThanhToan(don);

            if (thanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan)
                return "Đơn này đã được ghi nhận thanh toán trước đó.";

            thanhToan.TrangThai = MaTrangThai.ThanhToanDaThanhToan;
            thanhToan.NgayThanhToan = DateTime.Now;
            _repository.LuuThayDoi();

            return "Đã check-in và thu đủ tiền.";
        }

        // Khách chưa chọn phương thức thì coi như trả tiền mặt (COD)
        private static ThanhToan LayHoacTaoThanhToan(DonDatPhong don)
        {
            if (don.ThanhToan == null)
            {
                don.ThanhToan = new ThanhToan
                {
                    MaDonDatPhong = don.MaDonDatPhong,
                    PhuongThuc = "COD",
                    SoTien = don.TongTien,
                    TrangThai = "Chờ thanh toán"
                };
            }

            return don.ThanhToan;
        }

        private static bool ChuaChuoi(string nguon, string can)
        {
            return nguon != null
                && nguon.IndexOf(can, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static DonAdminDto ChuyenSangDto(DonDatPhong don)
        {
            ThanhToan thanhToan = don.ThanhToan;

            return new DonAdminDto
            {
                MaDonDatPhong = don.MaDonDatPhong,
                TenKhach = don.NguoiDung == null ? "" : don.NguoiDung.HoTen,
                Email = don.NguoiDung == null ? "" : don.NguoiDung.Email,
                SoDienThoai = don.NguoiDung == null ? "" : don.NguoiDung.SoDienThoai,
                TenHomestay = don.Homestay == null ? "" : don.Homestay.TenHomestay,
                NgayDat = don.NgayDat,
                NgayNhanPhong = don.NgayNhanPhong,
                NgayTraPhong = don.NgayTraPhong,
                SoLuongKhach = don.SoLuongKhach,
                TongTien = don.TongTien,
                TrangThai = don.TrangThai,
                GhiChu = don.GhiChu,
                PhuongThuc = thanhToan == null ? null : thanhToan.PhuongThuc,
                TrangThaiThanhToan = thanhToan == null
                    ? MaTrangThai.ThanhToanChuaCo
                    : thanhToan.NgayCoc.HasValue
                        && thanhToan.TrangThai != MaTrangThai.ThanhToanDaThanhToan
                        ? QuyTacDatCoc.TrangThaiDaCoc
                        : thanhToan.TrangThai,
                TienCoc = thanhToan == null ? null : thanhToan.TienCoc,
                DaThanhToan = thanhToan != null
                    && thanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan,
                CoYeuCauHuyChoDuyet = don.YeuCauHuys.Any(
                    x => x.TrangThai == MaTrangThai.YeuCauChoDuyet),
                CanHoanTien = QuyTacHoanTien.CanHoanTien(thanhToan)
            };
        }
    }

    public static class QuyTacDatCoc
    {
        public const decimal TyLeCoc = 0.3m;

        // Chỉ dùng để hiển thị, không lưu xuống database
        public const string TrangThaiDaCoc = "Đã đặt cọc";

        public static decimal TinhTienCoc(decimal tongTien)
        {
            return Math.Round(tongTien * TyLeCoc, 0, MidpointRounding.AwayFromZero);
        }
    }

    public static class QuyTacHuy
    {
        public const int GioNhanPhong = 14;
        public const int SoGioHuyTruoc = 12;

        public static bool ConHanHuy(DateTime ngayNhan, DateTime bayGio)
        {
            return bayGio <= ngayNhan.Date.AddHours(GioNhanPhong - SoGioHuyTruoc);
        }
    }

    // Dùng chung cho Hủy đơn và Duyệt yêu cầu hủy
    public static class QuyTacHoanTien
    {
        // Cọc QR (hoặc khoản đã ghi nhận thu) thì hủy đơn phải hoàn lại.
        // Khoản đã hoàn rồi thì không hoàn lần nữa.
        public static bool CanHoanTien(ThanhToan thanhToan)
        {
            return thanhToan != null
                && thanhToan.TrangThai != MaTrangThai.ThanhToanDaHoanTien
                && (thanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan
                    || thanhToan.NgayCoc.HasValue
                    || thanhToan.PhuongThuc == MaTrangThai.PhuongThucQr);
        }

        // Thanh toán QR của dự án là mô phỏng nên "hoàn tiền" chỉ là ghi nhận trạng thái.
        // Khi nối cổng thanh toán thật, gọi lệnh hoàn tiền của cổng tại đây.
        // Trả về true nếu vừa hoàn tiền; chưa lưu, nơi gọi tự lưu cùng thay đổi khác.
        public static bool TuDongHoanTien(ThanhToan thanhToan)
        {
            if (!CanHoanTien(thanhToan))
                return false;

            thanhToan.TrangThai = MaTrangThai.ThanhToanDaHoanTien;
            return true;
        }
    }
}
