using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using System;
using System.Collections.Generic;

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
            string ghiChu)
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
                return "Homestay đã có người đặt trong khoảng thời gian này.";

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

            _donDatPhongRepository.Them(donDatPhong);

            return "Đặt phòng thành công!";
        }
        public List<DonDatPhong> LayLichSuDatPhong(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new List<DonDatPhong>();

            return _donDatPhongRepository.LayTheoNguoiDung(maNguoiDung);
        }
    }

}