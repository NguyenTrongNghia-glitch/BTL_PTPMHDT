using System;
using System.Globalization;
using System.Web.UI;
using System.Linq;
using Application.DTOs;
using Domain.Entities;
using Application.DTOs.Homestays;
using Application.Interfaces.Services;
using Presentation.App_Start;

namespace Presentation.Pages
{
    public partial class ChiTiet : Page
    {
        private Infrastructure.Data.DbContext _context;
        private IHomestayService _service;
        private IDanhGiaService _danhGiaService;

        private int MaHomestay
        {
            get
            {
                int ma;
                return int.TryParse(Request.QueryString["id"], out ma) ? ma : 0;
            }
        }

        private int MaNguoiDung
        {
            get
            {
                // Chỉ khách hàng mới được đánh giá
                return Convert.ToString(Session["VaiTro"]) == "KhachHang"
                    ? Convert.ToInt32(Session["MaNguoiDung"])
                    : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            _service = HomestayServiceFactory.Create(out _context);

            _danhGiaService =
                HomestayServiceFactory.CreateDanhGiaService(_context);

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

            HienThiDanhGia();
            HienThiFormDanhGia();
        }

        private void HienThiDanhGia()
        {
            var danhSach = _danhGiaService.LayTheoHomestay(MaHomestay);

            lblTongDanhGia.Text = danhSach.Count == 0
                ? "Chưa có đánh giá nào."
                : "★ " + danhSach.Average(x => x.SoSao).ToString(
                        "0.0",
                        CultureInfo.GetCultureInfo("vi-VN"))
                    + " / 5 (" + danhSach.Count + " đánh giá)";

            var trang = PhanTrang<DanhGia>.Tao(
                danhSach,
                PhanTrangHelper.LayTrang(Request),
                5);

            rptDanhGia.DataSource = trang.DuLieu;
            rptDanhGia.DataBind();

            litPhanTrang.Text = PhanTrangHelper.TaoHtml(
                Request,
                trang.TrangHienTai,
                trang.TongSoTrang);
        }

        private void HienThiFormDanhGia()
        {
            bool duocDanhGia =
                _danhGiaService.CoTheDanhGia(MaNguoiDung, MaHomestay);

            pnlGuiDanhGia.Visible = duocDanhGia;
            pnlChuaDuocDanhGia.Visible = !duocDanhGia;

            if (!duocDanhGia)
                return;

            DanhGia cu =
                _danhGiaService.LayCuaNguoiDung(MaNguoiDung, MaHomestay);

            if (cu != null)
            {
                rblSoSao.SelectedValue = cu.SoSao.ToString();
                txtBinhLuan.Text = cu.NoiDung;
                btnGuiDanhGia.Text = "Cập nhật đánh giá";
            }
        }

        protected string TaoTienNghi()
        {
            var homestay = _service.GetById(MaHomestay);

            if (homestay == null || homestay.TienNghis.Count == 0)
                return "<li class=\"none\">Chưa có thông tin tiện nghi.</li>";

            return string.Concat(homestay.TienNghis.Select(
                ten => "<li>" + Server.HtmlEncode(ten) + "</li>"));
        }

        protected string HienSao(object soSao)
        {
            int so = Math.Min(Math.Max(Convert.ToInt32(soSao), 0), 5);

            return new string('★', so) + new string('☆', 5 - so);
        }

        protected void BtnGuiDanhGia_Click(object sender, EventArgs e)
        {
            int soSao;
            int.TryParse(rblSoSao.SelectedValue, out soSao);

            lblThongBaoDanhGia.Text = Server.HtmlEncode(
                _danhGiaService.GuiDanhGia(
                    MaNguoiDung,
                    MaHomestay,
                    soSao,
                    txtBinhLuan.Text));

            HienThiDanhGia();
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