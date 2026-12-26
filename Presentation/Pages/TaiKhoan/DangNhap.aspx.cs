using System;
using System.Web.UI;
using Application.Interfaces.Services;
using Presentation.App_Start;

namespace Presentation.Pages.TaiKhoan
{
    public partial class DangNhap : Page
    {
        private Infrastructure.Data.DbContext _context;
        private ITaiKhoanService _taiKhoanService;

        protected void Page_Load(object sender, EventArgs e)
        {
            _taiKhoanService =
                HomestayServiceFactory.CreateTaiKhoanService(
                    out _context);

            if (!IsPostBack && Request.QueryString["dangky"] == "1")
            {
                lblThongBao.Text = "Đăng ký thành công! Vui lòng đăng nhập.";
                lblThongBao.CssClass = "login-message login-success";
            }
        }

        protected void BtnDangNhap_Click(object sender, EventArgs e)
        {
            Page.Validate("DangNhap");

            if (!Page.IsValid)
                return;

            var nguoiDung = _taiKhoanService.DangNhap(
                txtTaiKhoan.Text.Trim(),
                txtMatKhau.Text
            );

            if (nguoiDung == null)
            {
                lblThongBao.Text = "Tài khoản hoặc mật khẩu không chính xác.";
                lblThongBao.CssClass = "login-message";
                return;
            }

            Session.Clear();
            Session["MaNguoiDung"] = nguoiDung.MaNguoiDung;
            Session["HoTen"] = nguoiDung.HoTen;
            Session["VaiTro"] = nguoiDung.VaiTro;

            // Điều hướng theo quyền tài khoản
            if (nguoiDung.VaiTro == "Admin")
            {
                Response.Redirect(
                    ResolveUrl("~/Admin/Dashboard.aspx"),
                    false);
            }
            else
            {
                string returnUrl = Session["ReturnUrl"] as string;

                Session.Remove("ReturnUrl");

                // Chỉ cho phép quay về đường dẫn nội bộ của website
                if (!string.IsNullOrWhiteSpace(returnUrl)
                    && returnUrl.StartsWith("/")
                    && !returnUrl.StartsWith("//"))
                {
                    Response.Redirect(returnUrl, false);
                }
                else
                {
                    Response.Redirect(
                        ResolveUrl("~/Default.aspx"),
                        false);
                }
            }

            Context.ApplicationInstance.CompleteRequest();
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_context != null)
                _context.Dispose();

            base.OnUnload(e);
        }
    }
}