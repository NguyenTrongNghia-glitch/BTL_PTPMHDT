using Application.Constants;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application.Services
{
    public class DatPhongService : IDatPhongService
    {
        private readonly IDonDatPhongRepository _donDatPhongRepository;
        private readonly IHomestayRepository _homestayRepository;

        public DatPhongService(
            IDonDatPhongRepository donDatPhongRepository,
            IHomestayRepository homestayRepository)
        {
            _donDatPhongRepository = donDatPhongRepository;
            _homestayRepository = homestayRepository;
        }

        public string DatPhong(
            int maNguoiDung,
            int maHomestay,
            DateTime ngayNhan,
            DateTime ngayTra,
            int soKhach,
            string ghiChu,
            string maCode = null)
        {
            if (maNguoiDung <= 0)
                return "Vui lòng đăng nhập trước khi đặt phòng.";

            if (maHomestay <= 0)
                return "Homestay không hợp lệ.";

            if (ngayNhan.Date < DateTime.Today)
                return "Ngày nhận phòng không được ở quá khứ.";

            if (ngayTra.Date <= ngayNhan.Date)
                return "Ngày trả phòng phải sau ngày nhận phòng.";

            if (soKhach <= 0)
                return "Số lượng khách không hợp lệ.";

            Homestay homestay =
                _homestayRepository.GetById(maHomestay);

            if (homestay == null || !homestay.TrangThai)
                return "Homestay hiện không khả dụng.";

            if (soKhach > homestay.SoLuongKhach)
                return "Số khách vượt quá sức chứa của Homestay.";

            bool daDuocDat =
                _donDatPhongRepository.KiemTraPhongDaDuocDat(
                    maHomestay,
                    ngayNhan.Date,
                    ngayTra.Date);

            if (daDuocDat)
                return "Homestay đã có người đặt hoặc tạm khóa trong khoảng thời gian này.";

            int soDem = (ngayTra.Date - ngayNhan.Date).Days;

            decimal tongTien = soDem * homestay.GiaMoiDem;

            DonDatPhong donDatPhong = new DonDatPhong
            {
                MaNguoiDung = maNguoiDung,
                MaHomestay = maHomestay,
                NgayNhanPhong = ngayNhan.Date,
                NgayTraPhong = ngayTra.Date,
                SoLuongKhach = soKhach,
                TongTien = tongTien,
                TrangThai = "Chờ xác nhận",
                NgayDat = DateTime.Now,
                GhiChu = ghiChu
            };

            maCode = QuyTacMaGiam.ChuanHoa(maCode);

            if (maCode.Length == 0)
            {
                _donDatPhongRepository.Them(donDatPhong);
            }
            else
            {
                string loi = _donDatPhongRepository.ThemCoMaGiam(donDatPhong, maCode);

                if (loi != null)
                    return loi;
            }

            return "Đặt phòng thành công!";
        }
        // Chỉ hủy được trước giờ nhận phòng ít nhất 12 tiếng.
        // Đơn chưa xác nhận và chưa gửi cọc thì khách tự hủy, còn lại gửi Admin duyệt
        // Chỉ hủy được trước giờ nhận phòng ít nhất 12 tiếng
        // và khi Admin chưa xác nhận. Chưa gửi cọc thì khách tự hủy, đã gửi cọc thì gửi Admin duyệt
        public KieuHuy XacDinhKieuHuy(DonDatPhong don)
        {
            if (don == null
                || don.TrangThai != MaTrangThai.DonChoXacNhan
                || (don.ThanhToan != null
                    && don.ThanhToan.TrangThai == MaTrangThai.ThanhToanDaThanhToan)
                || !QuyTacHuy.ConHanHuy(don.NgayNhanPhong, DateTime.Now)
                || don.YeuCauHuys.Any(x => x.TrangThai == MaTrangThai.YeuCauChoDuyet))
            {
                return KieuHuy.KhongDuocHuy;
            }

            bool chuaChuyenTien =
                don.ThanhToan == null
                || (don.ThanhToan.PhuongThuc == "COD"
                    && !don.ThanhToan.NgayCoc.HasValue);

            return chuaChuyenTien
                ? KieuHuy.HuyNgay
                : KieuHuy.GuiYeuCau;
        }

        public string HuyDon(int maNguoiDung, int maDonDatPhong, string lyDo)
        {
            lyDo = (lyDo ?? "").Trim();

            if (lyDo.Length == 0)
                return "Vui lòng nhập lý do hủy.";

            if (lyDo.Length > 1000)
                return "Lý do hủy tối đa 1000 ký tự.";

            DonDatPhong don = _donDatPhongRepository.LayCuaNguoiDung(
                maDonDatPhong,
                maNguoiDung);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            KieuHuy kieu = XacDinhKieuHuy(don);

            if (kieu == KieuHuy.KhongDuocHuy)
                return "Đơn này không thể hủy. Chỉ hủy được khi Admin chưa xác nhận.";

            bool huyNgay = kieu == KieuHuy.HuyNgay;

            don.YeuCauHuys.Add(new YeuCauHuy
            {
                LyDoHuy = lyDo,
                NgayYeuCau = DateTime.Now,
                TrangThai = huyNgay ? "Đã duyệt" : "Chờ duyệt",
                NgayXuLy = huyNgay ? DateTime.Now : (DateTime?)null
            });

            if (huyNgay)
                don.TrangThai = "Đã hủy";

            _donDatPhongRepository.LuuThayDoi();

            return huyNgay
                ? "Đã hủy đơn hàng thành công."
                : "Đã gửi yêu cầu hủy. Vui lòng chờ Admin duyệt.";
        }


        // Nút check-in hiện với đơn đã xác nhận, đã cọc, chưa trả đủ và chưa tới ngày trả phòng
        public bool HienNutCheckIn(DonDatPhong don)
        {
            return don != null
                && don.TrangThai == MaTrangThai.DonDaXacNhan
                && don.ThanhToan != null
                && don.ThanhToan.NgayCoc.HasValue
                && don.ThanhToan.TrangThai != MaTrangThai.ThanhToanDaThanhToan
                && don.ThanhToan.TrangThai != MaTrangThai.ThanhToanDaHoanTien
                && DateTime.Today < don.NgayTraPhong.Date
                && !don.YeuCauHuys.Any(x => x.TrangThai == MaTrangThai.YeuCauChoDuyet);
        }

        // Chỉ bấm được từ ngày nhận phòng
        public bool CoTheCheckIn(DonDatPhong don)
        {
            return HienNutCheckIn(don)
                && DateTime.Today >= don.NgayNhanPhong.Date;
        }
        public string CheckIn(int maNguoiDung, int maDonDatPhong)
        {
            DonDatPhong don = _donDatPhongRepository.LayCuaNguoiDung(
                maDonDatPhong,
                maNguoiDung);

            if (don == null)
                return "Không tìm thấy đơn đặt phòng.";

            if (!CoTheCheckIn(don))
                return "Đơn này hiện không thể check-in.";

            // Đánh dấu đã trả đủ: trang Doanh thu sẽ tự cộng phần còn lại theo ngày này
            don.ThanhToan.TrangThai = MaTrangThai.ThanhToanDaThanhToan;
            don.ThanhToan.NgayThanhToan = DateTime.Now;
            _donDatPhongRepository.LuuThayDoi();

            return "Check-in phòng thành công!";
        }

        public List<DonDatPhong> LayLichSuDatPhong(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new List<DonDatPhong>();

            return _donDatPhongRepository.LayTheoNguoiDung(maNguoiDung);
        }
    }

}