using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface INguoiDungRepository
    {
        NguoiDung GetById(int maNguoiDung);

        NguoiDung GetByTaiKhoan(string taiKhoan);

        bool KiemTraEmailTonTai(string email);

        bool KiemTraTenDangNhapTonTai(string tenDangNhap);

        void Them(NguoiDung nguoiDung);

        void CapNhat(NguoiDung nguoiDung);
    }
}