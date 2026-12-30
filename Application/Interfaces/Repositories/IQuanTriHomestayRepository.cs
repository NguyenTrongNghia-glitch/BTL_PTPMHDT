using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IQuanTriHomestayRepository
    {
        List<Homestay> LayTatCa();
        List<LoaiHomestay> LayLoai();
        List<TienNghi> LayTienNghi();
        Homestay Lay(int ma);
        void Luu(Homestay h, string link, byte[] duLieu, string loaiNoiDung, List<int> tienNghi);
        bool CoDonDat(int ma);
        void Xoa(int ma);
    }
}