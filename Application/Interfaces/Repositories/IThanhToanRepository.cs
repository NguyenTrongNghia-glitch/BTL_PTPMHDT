using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IThanhToanRepository
    {
        ThanhToan LayTheoMaDon(int maDonDatPhong);

        DonDatPhong LayDonDatPhongCuaNguoiDung(
            int maDonDatPhong,
            int maNguoiDung);

        void Them(ThanhToan thanhToan);

        void CapNhat(ThanhToan thanhToan);
    }
}