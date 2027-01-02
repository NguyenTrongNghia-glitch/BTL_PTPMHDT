using Application.DTOs.Homestays;
using Application.Interfaces.Services;
using Application.Services;
using Presentation.App_Start;
using System;
using System.Globalization;
using System.Linq;
using System.Web.UI;

namespace Presentation.Pages
{
    public partial class DatPhong : Page
    {
        private Infrastructure.Data.DbContext _context;
        private IDatPhongService _datPhongService;
        private IHomestayService _homestayService;

        private int MaHomestay
        {
            get
            {
                int ma;
                return int.TryParse(Request.QueryString["id"], out ma)
                    ? ma
                    : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Tài khoản Admin không đặt phòng (chặn cả khi gõ thẳng đường dẫn)
            if ((Session["VaiTro"] as string) == "Admin")
            {
                Response.Redirect(ResolveUrl("~/Default.aspx"), true);
            }

            _homestayService = HomestayServiceFactory.Create(out _context);

            if (!IsPostBack)
            {
                if (Session["MaNguoiDung"] == null)
                {
                    Response.Redirect(
                        ResolveUrl("~/Pages/TaiKhoan/DangNhap.aspx"));
                    return;
                }

                DateTime ngayNhan = DateTime.Today.AddDays(1);

                txtNgayNhan.Text = ngayNhan.ToString("yyyy-MM-dd");
                txtNgayTra.Text = ngayNhan.AddDays(1).ToString("yyyy-MM-dd");

                HienThiHomestay();
                TinhTien(null, EventArgs.Empty);
            }
        }

        private void HienThiHomestay()
        {
            HomestayListDto homestay =
                _homestayService.GetById(MaHomestay);

            if (homestay == null)
            {
                btnXacNhan.Enabled = false;
                lblThongBao.Text = "Không tìm thấy Homestay.";
                return;
            }

            lblTenHomestay.Text = homestay.TenHomestay;

            lblGiaMoiDem.Text = homestay.GiaMoiDem.ToString(
                "N0",
                CultureInfo.GetCultureInfo("vi-VN")) + " đ";

            imgHomestay.ImageUrl = string.IsNullOrWhiteSpace(homestay.AnhDaiDien)
                ? ResolveUrl("~/Images/no-image.png")
                : ResolveUrl(homestay.AnhDaiDien);
        }

        protected void TinhTien(object sender, EventArgs e)
        {
            HomestayListDto homestay =
                _homestayService.GetById(MaHomestay);

            if (homestay == null)
                return;

            DateTime ngayNhan;
            DateTime ngayTra;

            if (!DateTime.TryParse(txtNgayNhan.Text, out ngayNhan)
                || !DateTime.TryParse(txtNgayTra.Text, out ngayTra)
                || ngayTra.Date <= ngayNhan.Date)
            {
                lblSoDem.Text = "0";
                lblTongTien.Text = "0 đ";
                lblMaGiam.Visible = false;
                return;
            }

            int soDem = (ngayTra.Date - ngayNhan.Date).Days;

            decimal tongTien = soDem * homestay.GiaMoiDem;

            lblSoDem.Text = soDem.ToString();

            lblTongTien.Text = tongTien.ToString(
                "N0",
                CultureInfo.GetCultureInfo("vi-VN")) + " đ";

            HienMaGiam(tongTien);
        }

        // Chỉ xem trước; lúc xác nhận service sẽ kiểm tra lại
        private void HienMaGiam(decimal tongTien)
        {
            string code = txtMaGiam.Text.Trim();
            lblMaGiam.Visible = code.Length > 0;
            if (code.Length == 0) return;

            int maNguoiDung;
            int.TryParse(Convert.ToString(Session["MaNguoiDung"]), out maNguoiDung);

            var service = new MaGiamGiaService(
                new Infrastructure.Repositories.MaGiamGiaRepository(_context));

            decimal giam;
            string loi = service.XemTruoc(code, maNguoiDung, tongTien, out giam);
            var vi = CultureInfo.GetCultureInfo("vi-VN");

            lblMaGiam.CssClass = loi == null ? "m4-result ok" : "m4-result error";
            lblMaGiam.Text = Server.HtmlEncode(loi
                ?? "Giảm " + giam.ToString("N0", vi) + " đ. Còn phải trả "
                    + (tongTien - giam).ToString("N0", vi) + " đ.");
        }

        protected void BtnXacNhan_Click(object sender, EventArgs e)
        {
            int maNguoiDung;

            if (!int.TryParse(
                Convert.ToString(Session["MaNguoiDung"]),
                out maNguoiDung))
            {
                Response.Redirect(
                    ResolveUrl("~/Pages/TaiKhoan/DangNhap.aspx"));
                return;
            }

            DateTime ngayNhan;
            DateTime ngayTra;
            int soKhach;

            if (!DateTime.TryParse(txtNgayNhan.Text, out ngayNhan)
                || !DateTime.TryParse(txtNgayTra.Text, out ngayTra))
            {
                lblThongBao.Text = "Vui lòng chọn ngày nhận và trả phòng hợp lệ.";
                return;
            }

            if (!int.TryParse(txtSoKhach.Text, out soKhach))
            {
                lblThongBao.Text = "Vui lòng nhập số khách hợp lệ.";
                return;
            }

            _datPhongService =
                new Application.Services.DatPhongService(
                    new Infrastructure.Repositories.DonDatPhongRepository(_context),
                    new Infrastructure.Repositories.HomestayRepository(_context));

            string ketQua = _datPhongService.DatPhong(
                maNguoiDung,
                MaHomestay,
                ngayNhan,
                ngayTra,
                soKhach,
                txtGhiChu.Text.Trim(),
                txtMaGiam.Text);

            lblThongBao.Text = ketQua;

            if (ketQua.StartsWith(
    "Đặt phòng thành công!",
    StringComparison.Ordinal))
            {
                btnXacNhan.Enabled = false;

                int maDon = _context.DonDatPhongs
                    .Where(x => x.MaNguoiDung == maNguoiDung
                             && x.MaHomestay == MaHomestay)
                    .OrderByDescending(x => x.NgayDat)
                    .ThenByDescending(x => x.MaDonDatPhong)
                    .Select(x => x.MaDonDatPhong)
                    .FirstOrDefault();

                if (maDon > 0)
                {
                    Response.Redirect(
                        ResolveUrl("~/Pages/ThanhToan.aspx?id=" + maDon),
                        false);

                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                lblThongBao.Text =
                    "Đặt phòng thành công nhưng không tìm thấy mã đơn. "
                    + "Vui lòng kiểm tra lịch sử đặt phòng.";
            }
            else
            {
                lblThongBao.Text = ketQua;
            }

            TinhTien(null, EventArgs.Empty);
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