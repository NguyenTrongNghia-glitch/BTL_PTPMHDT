using System;
using System.Globalization;
using System.Web.UI;
using Application.DTOs.Homestays;
using Application.Interfaces.Services;
using Presentation.App_Start;

namespace Presentation.Pages
{
    public partial class ChiTiet : Page
    {
        private Infrastructure.Data.DbContext _context;
        private IHomestayService _service;

        protected void Page_Load(object sender, EventArgs e)
        {
            _service = HomestayServiceFactory.Create(out _context);

            if (!IsPostBack)
            {
                HienThiChiTiet();
            }
        }

        private void HienThiChiTiet()
        {
            int maHomestay;

            if (!int.TryParse(Request.QueryString["id"], out maHomestay)
                || maHomestay <= 0)
            {
                HienThiThongBao("Đường dẫn Homestay không hợp lệ.");
                return;
            }

            HomestayListDto homestay = _service.GetById(maHomestay);

            if (homestay == null)
            {
                HienThiThongBao("Không tìm thấy Homestay này.");
                return;
            }

            lblTenHomestay.Text = homestay.TenHomestay;
            lblDiaChi.Text = homestay.DiaChi;
            lblLoai.Text = homestay.TenLoai;

            lblGia.Text = homestay.GiaMoiDem.ToString(
                "N0",
                CultureInfo.GetCultureInfo("vi-VN")) + " VNĐ";

            lblSoKhach.Text = homestay.SoLuongKhach.ToString();
            lblPhongNgu.Text = homestay.SoPhongNgu.ToString();
            lblPhongTam.Text = homestay.SoPhongTam.ToString();

            litMoTa.Text = Server.HtmlEncode(
                homestay.MoTa ?? "Chưa có thông tin mô tả.");

            string anh = homestay.AnhDaiDien;

            if (string.IsNullOrWhiteSpace(anh))
            {
                imgHomestay.ImageUrl = ResolveUrl("~/Images/no-image.png");
            }
            else
            {
                imgHomestay.ImageUrl = ResolveUrl(anh);
            }

            pnlChiTiet.Visible = true;
            lblThongBao.Visible = false;
        }

        private void HienThiThongBao(string noiDung)
        {
            pnlChiTiet.Visible = false;
            lblThongBao.Text = noiDung;
            lblThongBao.Visible = true;
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_context != null)
            {
                _context.Dispose();
            }

            base.OnUnload(e);
        }
    }
}