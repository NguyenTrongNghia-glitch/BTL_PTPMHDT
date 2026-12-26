using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IDanhGiaRepository
    {
        List<DanhGia> LayTheoHomestay(int maHomestay);

        DanhGia LayCuaNguoiDung(int maNguoiDung, int maHomestay);

        bool DaTungLuuTru(int maNguoiDung, int maHomestay);

        void Them(DanhGia danhGia);

        void LuuThayDoi();
    }
}
