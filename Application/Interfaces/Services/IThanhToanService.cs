namespace Application.Interfaces.Services
{
    public interface IThanhToanService
    {
        string TaoYeuCauThanhToan(
            int maNguoiDung,
            int maDonDatPhong,
            string phuongThuc,
            string maGiaoDich);
    }
}