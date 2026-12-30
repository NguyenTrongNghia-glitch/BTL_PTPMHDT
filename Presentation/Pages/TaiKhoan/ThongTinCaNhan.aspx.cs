using System;
using System.Web.UI;
using Application.Interfaces.Services;
using Presentation.App_Start;

namespace Presentation.Pages.TaiKhoan
{
    public partial class ThongTinCaNhan : Presentation.Security.LoginRequiredPage
    {
        private Infrastructure.Data.DbContext _context;
        private ITaiKhoanService _taiKhoanService;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MaNguoiDung"] == null)
            {
                Response.Redirect(
                    ResolveUrl("~/Pages/TaiKhoan/DangNhap.aspx"));
                return;
            }

            _taiKhoanService =
                HomestayServiceFactory.CreateTaiKhoanService(
                    out _context);

            if (!IsPostBack)
            {
                HienThiThongTin();
            }
        }

        private void HienThiThongTin()
        {
            int maNguoiDung =
                Convert.ToInt32(Session["MaNguoiDung"]);

            var nguoiDung =
                _taiKhoanService.LayThongTin(maNguoiDung);

            if (nguoiDung == null)
            {
                Session.Clear();
                Response.Redirect(
                    ResolveUrl("~/Pages/TaiKhoan/DangNhap.aspx"));
                return;
            }

            txtHoTen.Text = nguoiDung.HoTen;
            txtEmail.Text = nguoiDung.Email;
            txtSoDienThoai.Text = nguoiDung.SoDienThoai;
            txtDiaChi.Text = nguoiDung.DiaChi;
        }

        protected void BtnCapNhat_Click(object sender, EventArgs e)
        {
            Page.Validate("CapNhat");

            if (!Page.IsValid)
                return;

            int maNguoiDung =
                Convert.ToInt32(Session["MaNguoiDung"]);

            string ketQua =
                _taiKhoanService.CapNhatThongTin(
                    maNguoiDung,
                    txtHoTen.Text,
                    txtEmail.Text,
                    txtSoDienThoai.Text,
                    txtDiaChi.Text
                );

            lblThongBao.Text = ketQua;

            if (ketQua == "Cập nhật thông tin thành công.")
            {
                Session["HoTen"] = txtHoTen.Text.Trim();
                lblThongBao.ForeColor =
                    System.Drawing.Color.Green;
            }
            else
            {
                lblThongBao.ForeColor =
                    System.Drawing.Color.Red;
            }
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_context != null)
                _context.Dispose();

            base.OnUnload(e);
        }
    }
}