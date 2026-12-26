
using System;
using System.Globalization;
using System.Web.UI;
using Application.DTOs;
using Application.DTOs.Homestays;
using Application.Interfaces.Services;
using Presentation.App_Start;

namespace Presentation
{
    public partial class Default : Page
    {
        private Infrastructure.Data.DbContext _context;
        private IHomestayService _service;

        protected void Page_Load(object sender, EventArgs e)
        {
            _service = HomestayServiceFactory.Create(
                out _context
            );

            if (!IsPostBack)
            {
                LoadHomestay();
            }
        }

        private void LoadHomestay()
        {
            var danhSach = _service.GetAll();

            var trang = PhanTrang<HomestayListDto>.Tao(
                danhSach,
                PhanTrangHelper.LayTrang(Request),
                6);

            rptHomestay.DataSource = trang.DuLieu;
            rptHomestay.DataBind();

            litPhanTrang.Text = PhanTrangHelper.TaoHtml(
                Request,
                trang.TrangHienTai,
                trang.TongSoTrang);

            pnlKhongCoHomestay.Visible =
                danhSach.Count == 0;
        }

        protected void BtnTimKiem_Click(
            object sender,
            EventArgs e)
        {
            DateTime ngayNhan;
            DateTime ngayTra;

            if (!DateTime.TryParseExact(
                txtNgayNhan.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out ngayNhan)
                ||
                !DateTime.TryParseExact(
                txtNgayTra.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out ngayTra))
            {
                Response.Redirect(
                    ResolveUrl("~/Pages/DanhSach.aspx")
                );
                return;
            }

            if (ngayNhan.Date < DateTime.Today ||
                ngayTra.Date <= ngayNhan.Date)
            {
                Response.Redirect(
                    ResolveUrl("~/Pages/DanhSach.aspx")
                );
                return;
            }

            string diaDiem =
                Server.UrlEncode(txtDiaDiem.Text.Trim());

            string soKhach =
                Server.UrlEncode(ddlSoKhach.SelectedValue);

            Response.Redirect(
                ResolveUrl("~/Pages/DanhSach.aspx")
                + "?tuKhoa=" + diaDiem
                + "&ngayNhan=" + ngayNhan.ToString("yyyy-MM-dd")
                + "&ngayTra=" + ngayTra.ToString("yyyy-MM-dd")
                + "&soKhach=" + soKhach
            );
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
