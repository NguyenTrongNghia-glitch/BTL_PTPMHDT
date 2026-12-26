using System;
using System.Web.UI;
using Application.Interfaces.Services;
using Presentation.App_Start;

namespace Presentation.Pages.TaiKhoan
{
    public partial class DangKy : Page
    {
        private Infrastructure.Data.DbContext _context;
        private ITaiKhoanService _taiKhoanService;

        protected void Page_Load(object sender, EventArgs e)
        {
            _taiKhoanService =
                HomestayServiceFactory.CreateTaiKhoanService(
                    out _context);
        }

        protected void BtnDangKy_Click(object sender, EventArgs e)
        {
            Page.Validate("DangKy");

            if (!Page.IsValid)
                return;

            string ketQua = _taiKhoanService.DangKy(
                txtHoTen.Text,
                txtEmail.Text,
                txtTenDangNhap.Text,
                txtMatKhau.Text,
                txtSoDienThoai.Text);

            if (ketQua == "Đăng ký tài khoản thành công.")
            {
                Response.Redirect(
                    ResolveUrl("~/Pages/TaiKhoan/DangNhap.aspx?dangky=1"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            lblThongBao.Text = ketQua;
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_context != null)
                _context.Dispose();

            base.OnUnload(e);
        }
    }
}