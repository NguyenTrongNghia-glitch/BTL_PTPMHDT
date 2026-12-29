using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IQuanTriTaiKhoanRepository
    {
        List<NguoiDung> LayTatCa();
        NguoiDung Lay(int maNguoiDung);
        bool CoDonDat(int maNguoiDung);
        void Xoa(NguoiDung nguoiDung);
        void LuuThayDoi();
    }
}
