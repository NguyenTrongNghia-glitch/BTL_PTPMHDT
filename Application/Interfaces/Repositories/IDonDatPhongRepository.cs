using System;
using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IDonDatPhongRepository
    {
        bool KiemTraPhongDaDuocDat(
            int maHomestay,
            DateTime ngayNhan,
            DateTime ngayTra);

        // Kiểm tra và thêm đơn trong cùng một transaction để giảm nguy cơ đặt trùng.
        bool ThemNeuConTrongLich(DonDatPhong donDatPhong);

        // Kiểm tra lịch + mã giảm giá và thêm đơn trong một transaction.
        // Trả về null nếu thành công, ngược lại là lý do
        string ThemCoMaGiam(DonDatPhong donDatPhong, string maCode);

        void Them(DonDatPhong donDatPhong);

        List<DonDatPhong> LayTheoNguoiDung(int maNguoiDung);

        DonDatPhong LayCuaNguoiDung(int maDonDatPhong, int maNguoiDung);

        void LuuThayDoi();
    }
}