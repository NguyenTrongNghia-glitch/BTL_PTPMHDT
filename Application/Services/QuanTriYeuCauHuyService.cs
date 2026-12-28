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
    public class QuanTriYeuCauHuyService : IQuanTriYeuCauHuyService
    {
        private readonly IQuanTriDonRepository _repository;

        public QuanTriYeuCauHuyService(IQuanTriDonRepository repository)
        {
            _repository = repository;
        }

        public List<YeuCauHuyAdminDto> LayDanhSachChoDuyet()
        {
            return _repository.LayYeuCauHuyChoDuyet()
                .Select(ChuyenSangDto)
                .ToList();
        }

        // Duyệt: yêu cầu thành "Đã duyệt", đơn thành "Đã hủy"
        public string Duyet(int maYeuCau)
        {
            YeuCauHuy yeuCau = _repository.LayYeuCauHuyTheoMa(maYeuCau);

            if (yeuCau == null)
                return "Không tìm thấy yêu cầu hủy.";

            if (yeuCau.TrangThai != MaTrangThai.YeuCauChoDuyet)
                return "Yêu cầu này đã được xử lý.";

            DonDatPhong don = yeuCau.DonDatPhong;

            if (don.ThanhToan != null
                && don.ThanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan)
            {
                return "Khách đã check-in và trả đủ tiền nên không thể duyệt hủy. Hãy chọn Từ chối.";
            }

            if (don.TrangThai == MaTrangThai.DonDaHoanThanh
                || don.TrangThai == MaTrangThai.DonDaHuy
                || don.TrangThai == MaTrangThai.DonDaTuChoi)
            {
                return "Đơn đang ở trạng thái \"" + don.TrangThai
                    + "\" nên không thể duyệt hủy. Hãy chọn Từ chối.";
            }

            yeuCau.TrangThai = MaTrangThai.YeuCauDaDuyet;
            yeuCau.NgayXuLy = DateTime.Now;
            don.TrangThai = MaTrangThai.DonDaHuy;
            bool daHoanTien = QuyTacHoanTien.TuDongHoanTien(don.ThanhToan);

            _repository.LuuThayDoi();

            return daHoanTien
                ? "Đã duyệt hủy và tự động hoàn tiền cho khách."
                : "Đã duyệt yêu cầu hủy.";
        }

        // Từ chối: yêu cầu thành "Đã từ chối", đơn giữ nguyên
        public string TuChoi(int maYeuCau)
        {
            YeuCauHuy yeuCau = _repository.LayYeuCauHuyTheoMa(maYeuCau);

            if (yeuCau == null)
                return "Không tìm thấy yêu cầu hủy.";

            if (yeuCau.TrangThai != MaTrangThai.YeuCauChoDuyet)
                return "Yêu cầu này đã được xử lý.";

            yeuCau.TrangThai = MaTrangThai.YeuCauDaTuChoi;
            yeuCau.NgayXuLy = DateTime.Now;
            _repository.LuuThayDoi();

            return "Đã từ chối yêu cầu hủy. Đơn giữ nguyên.";
        }

        private static YeuCauHuyAdminDto ChuyenSangDto(YeuCauHuy yeuCau)
        {
            DonDatPhong don = yeuCau.DonDatPhong;
            ThanhToan thanhToan = don.ThanhToan;

            return new YeuCauHuyAdminDto
            {
                MaYeuCauHuy = yeuCau.MaYeuCauHuy,
                MaDonDatPhong = yeuCau.MaDonDatPhong,
                TenKhach = don.NguoiDung == null ? "" : don.NguoiDung.HoTen,
                TenHomestay = don.Homestay == null ? "" : don.Homestay.TenHomestay,
                LyDoHuy = yeuCau.LyDoHuy,
                NgayYeuCau = yeuCau.NgayYeuCau,
                TrangThaiYeuCau = yeuCau.TrangThai,
                TrangThaiDon = don.TrangThai,
                TongTien = don.TongTien,
                PhuongThuc = thanhToan == null ? null : thanhToan.PhuongThuc,
                TrangThaiThanhToan = thanhToan == null
                    ? MaTrangThai.ThanhToanChuaCo
                    : thanhToan.TrangThai,
                DaThanhToan = thanhToan != null
                    && thanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan,
                CanHoanTien = QuyTacHoanTien.CanHoanTien(thanhToan)
            };
        }
    }
}
