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

            don.TrangThai = MaTrangThai.DonDaXacNhan;
            _repository.LuuThayDoi();

            return "Đã xác nhận đơn.";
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

            don.TrangThai = MaTrangThai.DonDaHoanThanh;
            _repository.LuuThayDoi();

            return "Đã đánh dấu đơn hoàn thành.";
        }

        // Hủy đơn chủ động từ phía Admin, dùng cho đơn đang chờ hoặc đã xác nhận
        public string HuyDon(int maDon)
        {
            DonDatPhong don = _repository.LayDonTheoMa(maDon);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (don.TrangThai != MaTrangThai.DonChoXacNhan
                && don.TrangThai != MaTrangThai.DonDaXacNhan)
            {
                return "Chỉ có thể hủy đơn đang chờ xác nhận hoặc đã xác nhận.";
            }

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

        // Chỉ ghi nhận thanh toán khi đơn đã hoàn thành
        public string GhiNhanDaThanhToan(int maDon)
        {
            DonDatPhong don = _repository.LayDonTheoMa(maDon);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (don.TrangThai != MaTrangThai.DonDaHoanThanh)
                return "Chỉ ghi nhận thanh toán cho đơn đã hoàn thành.";

            ThanhToan thanhToan = don.ThanhToan;

            if (thanhToan == null)
                return "Khách chưa chọn phương thức thanh toán.";

            if (thanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan)
                return "Đơn này đã được ghi nhận thanh toán trước đó.";

            thanhToan.TrangThai = MaTrangThai.ThanhToanDaThanhToan;
            thanhToan.NgayThanhToan = DateTime.Now;
            _repository.LuuThayDoi();

            return "Đã ghi nhận thanh toán.";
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
                    : thanhToan.TrangThai,
                DaThanhToan = thanhToan != null
                    && thanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan,
                CoYeuCauHuyChoDuyet = don.YeuCauHuys.Any(
                    x => x.TrangThai == MaTrangThai.YeuCauChoDuyet),
                CanHoanTien = QuyTacHoanTien.CanHoanTien(thanhToan)
            };
        }
    }

    // Dùng chung cho Hủy đơn và Duyệt yêu cầu hủy
    public static class QuyTacHoanTien
    {
        // QR: khách chuyển khoản trước khi nhận phòng nên hủy thì phải hoàn.
        // COD: chỉ trả khi nhận phòng nên không phải hoàn, trừ khi đã được ghi nhận thanh toán.
        // Khoản đã hoàn rồi thì không hoàn lần nữa.
        public static bool CanHoanTien(ThanhToan thanhToan)
        {
            return thanhToan != null
                && thanhToan.TrangThai != MaTrangThai.ThanhToanDaHoanTien
                && (thanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan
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
