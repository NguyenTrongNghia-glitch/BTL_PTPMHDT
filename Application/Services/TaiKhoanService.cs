using System;
using System.Net.Mail;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services
{
    public class TaiKhoanService : ITaiKhoanService
    {
        private readonly INguoiDungRepository _repository;

        public TaiKhoanService(INguoiDungRepository repository)
        {
            _repository = repository;
        }

        // ĐĂNG KÝ
        public string DangKy(
            string hoTen,
            string email,
            string tenDangNhap,
            string matKhau,
            string soDienThoai)
        {
            hoTen = (hoTen ?? "").Trim();
            email = (email ?? "").Trim().ToLowerInvariant();
            tenDangNhap = (tenDangNhap ?? "").Trim();
            soDienThoai = (soDienThoai ?? "").Trim();

            if (hoTen.Length == 0 ||
                email.Length == 0 ||
                tenDangNhap.Length == 0 ||
                matKhau == null ||
                soDienThoai.Length == 0)
            {
                return "Vui lòng nhập đầy đủ thông tin.";
            }

            if (hoTen.Length > 100 ||
                email.Length > 100 ||
                tenDangNhap.Length > 50 ||
                soDienThoai.Length > 15)
            {
                return "Thông tin nhập vào vượt quá độ dài cho phép.";
            }

            if (matKhau.Length < 8)
            {
                return "Mật khẩu phải có ít nhất 8 ký tự.";
            }

            try
            {
                var diaChiEmail = new MailAddress(email);

                if (diaChiEmail.Address != email)
                    return "Email không hợp lệ.";
            }
            catch
            {
                return "Email không hợp lệ.";
            }

            if (_repository.KiemTraEmailTonTai(email))
            {
                return "Email này đã được đăng ký.";
            }

            if (_repository.KiemTraTenDangNhapTonTai(tenDangNhap))
            {
                return "Tên đăng nhập đã tồn tại.";
            }

            NguoiDung nguoiDung = new NguoiDung
            {
                HoTen = hoTen,
                Email = email,
                TenDangNhap = tenDangNhap,
                MatKhau = PasswordHelper.HashPassword(matKhau),
                SoDienThoai = soDienThoai,
                DiaChi = "",
                VaiTro = "KhachHang",
                TrangThai = true,
                NgayTao = DateTime.Now
            };

            _repository.Them(nguoiDung);

            return "Đăng ký tài khoản thành công.";
        }

        // ĐĂNG NHẬP
        public NguoiDung DangNhap(
    string taiKhoan,
    string matKhau)
        {
            taiKhoan = (taiKhoan ?? "").Trim();

            if (taiKhoan.Length == 0 ||
                string.IsNullOrEmpty(matKhau))
            {
                return null;
            }

            // Chuẩn hóa email nếu người dùng đăng nhập bằng email
            if (taiKhoan.Contains("@"))
            {
                taiKhoan = taiKhoan.ToLowerInvariant();
            }

            NguoiDung nguoiDung =
                _repository.GetByTaiKhoan(taiKhoan);

            if (nguoiDung == null || !nguoiDung.TrangThai)
                return null;

            if (!PasswordHelper.VerifyPassword(
                matKhau,
                nguoiDung.MatKhau))
            {
                return null;
            }

            return nguoiDung;
        }
        // LẤY THÔNG TIN CÁ NHÂN
        public NguoiDung LayThongTin(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return null;

            NguoiDung nguoiDung =
                _repository.GetById(maNguoiDung);

            if (nguoiDung == null || !nguoiDung.TrangThai)
                return null;

            return nguoiDung;
        }

        // CẬP NHẬT THÔNG TIN
        public string CapNhatThongTin(
            int maNguoiDung,
            string hoTen,
            string email,
            string soDienThoai,
            string diaChi)
        {
            NguoiDung nguoiDung = LayThongTin(maNguoiDung);

            if (nguoiDung == null)
                return "Không tìm thấy tài khoản.";

            hoTen = (hoTen ?? "").Trim();
            email = (email ?? "").Trim().ToLowerInvariant();
            soDienThoai = (soDienThoai ?? "").Trim();
            diaChi = (diaChi ?? "").Trim();

            if (hoTen.Length == 0 ||
                email.Length == 0 ||
                soDienThoai.Length == 0)
            {
                return "Vui lòng nhập đầy đủ họ tên, email và số điện thoại.";
            }

            if (hoTen.Length > 100 ||
                email.Length > 100 ||
                soDienThoai.Length > 15 ||
                diaChi.Length > 255)
            {
                return "Thông tin vượt quá độ dài cho phép.";
            }

            try
            {
                var diaChiEmail = new MailAddress(email);

                if (diaChiEmail.Address != email)
                    return "Email không hợp lệ.";
            }
            catch
            {
                return "Email không hợp lệ.";
            }

            if (!string.Equals(
                nguoiDung.Email,
                email,
                StringComparison.OrdinalIgnoreCase)
                && _repository.KiemTraEmailTonTai(email))
            {
                return "Email đã được sử dụng bởi tài khoản khác.";
            }

            nguoiDung.HoTen = hoTen;
            nguoiDung.Email = email;
            nguoiDung.SoDienThoai = soDienThoai;
            nguoiDung.DiaChi = diaChi;

            _repository.CapNhat(nguoiDung);

            return "Cập nhật thông tin thành công.";
        }

        // ĐỔI MẬT KHẨU
        public string DoiMatKhau(
            int maNguoiDung,
            string matKhauCu,
            string matKhauMoi)
        {
            NguoiDung nguoiDung = LayThongTin(maNguoiDung);

            if (nguoiDung == null)
                return "Không tìm thấy tài khoản.";

            if (string.IsNullOrEmpty(matKhauCu) ||
                string.IsNullOrEmpty(matKhauMoi))
            {
                return "Vui lòng nhập đầy đủ mật khẩu.";
            }

            if (!PasswordHelper.VerifyPassword(
                matKhauCu,
                nguoiDung.MatKhau))
            {
                return "Mật khẩu hiện tại không chính xác.";
            }

            if (matKhauMoi.Length < 8)
                return "Mật khẩu mới phải có ít nhất 8 ký tự.";

            if (matKhauCu == matKhauMoi)
                return "Mật khẩu mới phải khác mật khẩu cũ.";

            nguoiDung.MatKhau =
                PasswordHelper.HashPassword(matKhauMoi);

            _repository.CapNhat(nguoiDung);

            return "Đổi mật khẩu thành công.";
        }
    }
}