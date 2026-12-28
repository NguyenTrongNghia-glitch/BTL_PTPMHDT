using System;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using Application.Constants;
using Application.DTOs.Admin;
using Application.Interfaces.Services;
using Presentation.App_Start;
using Presentation.Security;

namespace Presentation.Admin
{
    // Chỉ tài khoản có VaiTro = "Admin" mới vào được
    public partial class YeuCauHuy : AdminRequiredPage
    {
        private Infrastructure.Data.DbContext _context;
        private IQuanTriYeuCauHuyService _service;

        protected void Page_Load(object sender, EventArgs e)
        {
            _service = HomestayServiceFactory.CreateQuanTriYeuCauHuyService(out _context);

            // Repeater phải có dữ liệu ngay từ đầu để nhận được sự kiện nút bấm
            HienThiDanhSach();
        }

        private void HienThiDanhSach()
        {
            var danhSach = _service.LayDanhSachChoDuyet();

            rptYeuCau.DataSource = danhSach;
            rptYeuCau.DataBind();

            pnlKhongCo.Visible = danhSach.Count == 0;
        }

        protected void rptYeuCau_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int maYeuCau;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out maYeuCau))
                return;

            string thongBao;

            if (e.CommandName == "Duyet")
            {
                thongBao = _service.Duyet(maYeuCau);
            }
            else if (e.CommandName == "TuChoi")
            {
                thongBao = _service.TuChoi(maYeuCau);
            }
            else
            {
                return;
            }

            pnlThongBao.Visible = true;
            litThongBao.Text = HttpUtility.HtmlEncode(thongBao);

            HienThiDanhSach();
        }

        // Các hàm dưới đây được gọi từ phần khai báo của Repeater
        protected string MaHoa(object giaTri)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(giaTri));
        }

        protected string DinhNgay(object giaTri)
        {
            return Convert.ToDateTime(giaTri).ToString("dd/MM/yyyy");
        }

        protected string MoTaThanhToan(object phuongThuc, object trangThai, object canHoanTien)
        {
            if (phuongThuc == null || Convert.ToString(phuongThuc).Length == 0)
                return "Chưa chọn phương thức";

            string chu = Convert.ToString(phuongThuc) + " - " + Convert.ToString(trangThai);

            return Convert.ToBoolean(canHoanTien)
                ? HttpUtility.HtmlEncode(chu) + "<br /><small>Sẽ tự động hoàn tiền khi duyệt</small>"
                : HttpUtility.HtmlEncode(chu);
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_context != null)
                _context.Dispose();

            base.OnUnload(e);
        }
    }
}
