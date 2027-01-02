using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IMaGiamGiaRepository
    {
        List<MaGiamGia> LayTatCa();
        MaGiamGia Lay(int maGiam);
        MaGiamGia LayTheoCode(string code);

        // Các đơn có gắn mã (để đếm lượt)
        List<DonDatPhong> LayDonDungMa(int maGiam);

        void Them(MaGiamGia ma);
        void Xoa(MaGiamGia ma);
        void LuuThayDoi();
    }
}

