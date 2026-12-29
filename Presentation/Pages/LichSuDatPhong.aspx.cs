
using System;
using System.Linq;
using System.Web.UI.WebControls;
using Application.DTOs;
using Domain.Entities;
using Application.Interfaces.Services;
using Presentation.App_Start;
using Presentation.Security;

namespace Presentation.Pages
{
    public partial class LichSuDatPhong : UserRequiredPage
    {
        private Infrastructure.Data.DbContext _context;
        private IDatPhongService _datPhongService;

        protected void Page_Load(object sender, EventArgs e)
        {
            _datPhongService =
                HomestayServiceFactory.CreateDatPhongService(
                    out _context);

            if (!IsPostBack)
            {
                HienThiLichSu();
            }
        }

        private void HienThiLichSu()
        {
            int maNguoiDung =
                Convert.ToInt32(Session["MaNguoiDung"]);

            var danhSach =
                _datPhongService.LayLichSuDatPhong(maNguoiDung);

            var trang = PhanTrang<DonDatPhong>.Tao(
                danhSach,
                PhanTrangHelper.LayTrang(Request),
                5);

            rptLichSu.DataSource = trang.DuLieu;
            rptLichSu.DataBind();

            litPhanTrang.Text = PhanTrangHelper.TaoHtml(
                Request,
                trang.TrangHienTai,
                trang.TongSoTrang);

            pnlKhongCoDon.Visible =
                danhSach == null || danhSach.Count == 0;
        }

        protected bool CoTheHuy(object don)
        {
            return _datPhongService.XacDinhKieuHuy((DonDatPhong)don)
                != KieuHuy.KhongDuocHuy;
        }

        protected string ChuNutHuy(object don)
        {
            return _datPhongService.XacDinhKieuHuy((DonDatPhong)don)
                == KieuHuy.HuyNgay
                    ? "Hủy đơn hàng"
                    : "Gửi yêu cầu hủy";
        }
        protected bool HienNutCheckIn(object don)
        {
            return _datPhongService.HienNutCheckIn((DonDatPhong)don);
        }
        protected bool CoTheCheckIn(object don)
        {
            return _datPhongService.CoTheCheckIn((DonDatPhong)don);
        }

        // Đơn đã trả đủ tiền nghĩa là khách đã check-in (tự bấm hoặc Admin ghi nhận)
        protected bool DaCheckIn(object item)
        {
            var don = (DonDatPhong)item;

            return don.TrangThai == "Đã xác nhận"
                && don.ThanhToan != null
                && don.ThanhToan.TrangThai == "Đã thanh toán";
        }

        protected bool CanDatCoc(object item)
        {
            var don = (DonDatPhong)item;
            var tt = don.ThanhToan;

            return don.TrangThai == "Chờ xác nhận"
                && (tt == null || (tt.PhuongThuc == "COD" && !tt.NgayCoc.HasValue));
        }

        protected bool DangChoDuyet(object don)
        {
            return ((DonDatPhong)don).YeuCauHuys
                .Any(x => x.TrangThai == "Chờ duyệt");
        }

        protected void RptLichSu_ItemCommand(
     object source,
     RepeaterCommandEventArgs e)
        {
            int maDon;

            if ((e.CommandName != "Huy" && e.CommandName != "CheckIn")
                || !int.TryParse(Convert.ToString(e.CommandArgument), out maDon))
            {
                return;
            }

            int maNguoiDung = Convert.ToInt32(Session["MaNguoiDung"]);
            string ketQua;

            if (e.CommandName == "CheckIn")
            {
                ketQua = _datPhongService.CheckIn(maNguoiDung, maDon);
            }
            else
            {
                var txtLyDo = (TextBox)e.Item.FindControl("txtLyDo");
                ketQua = _datPhongService.HuyDon(maNguoiDung, maDon, txtLyDo.Text);
            }

            lblThongBao.Text = Server.HtmlEncode(ketQua);
            lblThongBao.Visible = true;

            HienThiLichSu();
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_context != null)
                _context.Dispose();

            base.OnUnload(e);
        }
    }
}
