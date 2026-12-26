using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IDanhGiaService
    {
        List<DanhGia> LayTheoHomestay(int maHomestay);

        DanhGia LayCuaNguoiDung(int maNguoiDung, int maHomestay);

        bool CoTheDanhGia(int maNguoiDung, int maHomestay);

        string GuiDanhGia(
            int maNguoiDung,
            int maHomestay,
            int soSao,
            string noiDung);
    }
}
