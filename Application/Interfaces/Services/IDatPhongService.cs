
using System;
using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IDatPhongService
    {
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
