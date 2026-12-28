using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IThongKeRepository
    {
        List<DonDatPhong> LayDon();
        List<YeuCauHuy> LayYeuCauTheoTrangThai(string trangThai);
        List<Homestay> LayHomestay();
    }
}
