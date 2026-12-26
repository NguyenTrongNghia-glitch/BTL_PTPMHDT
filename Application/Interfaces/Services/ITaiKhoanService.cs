using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface ITaiKhoanService
    {
        string DangKy(
            string hoTen,
            string email,
            string tenDangNhap,
            string matKhau,
            string soDienThoai);

        NguoiDung DangNhap(
            string taiKhoan,
            string matKhau);

        NguoiDung LayThongTin(int maNguoiDung);

        string CapNhatThongTin(
            int maNguoiDung,
            string hoTen,
            string email,
            string soDienThoai,
            string diaChi);

        string DoiMatKhau(
            int maNguoiDung,
            string matKhauCu,
            string matKhauMoi);
    }
}