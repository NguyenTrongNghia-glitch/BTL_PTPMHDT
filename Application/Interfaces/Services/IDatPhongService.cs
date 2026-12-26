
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

        string HuyDon(int maNguoiDung, int maDonDatPhong, string lyDo);

        string DatPhong(
            int maNguoiDung,
            int maHomestay,
            DateTime ngayNhan,
            DateTime ngayTra,
            int soKhach,
            string ghiChu);

        List<DonDatPhong> LayLichSuDatPhong(int maNguoiDung);
    }
}
