
using System;
using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Services
{
    public enum KieuHuy
    {
        KhongDuocHuy,
        HuyNgay,
        GuiYeuCau
    }

    public interface IDatPhongService
    {
        KieuHuy XacDinhKieuHuy(DonDatPhong don);
        bool HienNutCheckIn(DonDatPhong don);
        bool CoTheCheckIn(DonDatPhong don);

        string CheckIn(int maNguoiDung, int maDonDatPhong);
        string HuyDon(int maNguoiDung, int maDonDatPhong, string lyDo);

        string DatPhong(
            int maNguoiDung,
            int maHomestay,
            DateTime ngayNhan,
            DateTime ngayTra,
            int soKhach,
            string ghiChu,
            string maCode = null);

        List<DonDatPhong> LayLichSuDatPhong(int maNguoiDung);
    }
}
