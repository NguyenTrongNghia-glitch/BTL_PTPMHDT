using System;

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
    }
}