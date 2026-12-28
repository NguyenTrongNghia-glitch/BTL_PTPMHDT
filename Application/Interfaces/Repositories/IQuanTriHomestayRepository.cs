using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IQuanTriHomestayRepository
    {
        List<Homestay> LayTatCa();
        List<LoaiHomestay> LayLoai();
        Homestay Lay(int ma);
        void Luu(Homestay h, string link, byte[] duLieu, string loaiNoiDung);
        bool CoDonDat(int ma);
        void Xoa(int ma);
    }
}
