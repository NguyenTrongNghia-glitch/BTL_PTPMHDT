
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

        void Them(DonDatPhong donDatPhong);

        List<DonDatPhong> LayTheoNguoiDung(int maNguoiDung);

        DonDatPhong LayCuaNguoiDung(int maDonDatPhong, int maNguoiDung);

        void LuuThayDoi();
    }
}
