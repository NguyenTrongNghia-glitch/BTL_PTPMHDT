using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    // Truy vấn dùng riêng cho trang Admin: đơn đặt phòng và yêu cầu hủy
    public interface IQuanTriDonRepository
    {
        List<DonDatPhong> LayTatCaDon();

        DonDatPhong LayDonTheoMa(int maDon);

        List<YeuCauHuy> LayYeuCauHuyChoDuyet();

        YeuCauHuy LayYeuCauHuyTheoMa(int maYeuCau);

        void LuuThayDoi();
    }
}
