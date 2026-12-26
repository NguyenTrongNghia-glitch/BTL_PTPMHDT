
using System;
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

            rptLichSu.DataSource = danhSach;
            rptLichSu.DataBind();

            pnlKhongCoDon.Visible =
                danhSach == null || danhSach.Count == 0;
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_context != null)
                _context.Dispose();

            base.OnUnload(e);
        }
    }
}
