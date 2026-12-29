using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Application.DTOs;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;
using HS = Domain.Entities.Homestay;

namespace Presentation.Admin
{
    public partial class Homestay : AdminRequiredPage
    {
        private const int SoMoiTrang = 6;

        private Infrastructure.Data.DbContext _db;
        private QuanTriHomestayService _service;

        private QuanTriHomestayService Service
        {
            get { return _service ?? (_service = HomestayServiceFactory.CreateQuanTriHomestayService(out _db)); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            txtTim.Text = Request.QueryString["tim"] ?? "";
            var muc = ddlTrangThai.Items.FindByValue(Request.QueryString["tt"] ?? "");
            if (muc != null) ddlTrangThai.SelectedValue = muc.Value;
        }

        // Chạy sau khi nút đã xử lý xong, nên danh sách luôn đúng dữ liệu mới
        protected override void OnPreRender(EventArgs e)
        {
            Nap();
            HienThongBao(Session["ThongBaoHomestay"] as string);
            Session.Remove("ThongBaoHomestay");
            base.OnPreRender(e);
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_db != null) _db.Dispose();
            base.OnUnload(e);
        }

        private void Nap()
        {
            string tuKhoa = txtTim.Text.Trim();
            string trangThai = ddlTrangThai.SelectedValue;
            IEnumerable<HS> ds = Service.LayTatCa();

            if (tuKhoa.Length > 0)
                ds = ds.Where(x => Chua(x.TenHomestay, tuKhoa)
                    || Chua(x.KhuVuc, tuKhoa)
                    || (x.LoaiHomestay != null && Chua(x.LoaiHomestay.TenLoai, tuKhoa)));
            if (trangThai.Length > 0)
                ds = ds.Where(x => x.TrangThai == (trangThai == "1"));

            var trang = PhanTrang<HS>.Tao(ds, PhanTrangHelper.LayTrang(Request), SoMoiTrang);
            rpt.DataSource = trang.DuLieu;
            rpt.DataBind();

            litDem.Text = "Hiển thị " + trang.DuLieu.Count + "/" + trang.TongSoMuc + " homestay";
            pnlTrong.Visible = trang.TongSoMuc == 0;
            litPhanTrang.Text = PhanTrangHelper.TaoHtml(Request, trang.TrangHienTai, trang.TongSoTrang);
        }

        private static bool Chua(string nguon, string can)
        {
            return nguon != null && nguon.IndexOf(can, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        protected string Anh(object item)
        {
            var a = ((HS)item).HinhAnhs.OrderByDescending(x => x.AnhDaiDien).FirstOrDefault();
            return a == null ? "" : ResolveUrl(a.DuongDanAnh);
        }

        protected string Tien(object giaTri)
        {
            return Convert.ToDecimal(giaTri).ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";
        }

        protected bool CoDonDat(object ma)
        {
            return Service.CoDonDat(Convert.ToInt32(ma));
        }

        protected void btnLoc_Click(object sender, EventArgs e)
        {
            Response.Redirect(ResolveUrl("~/Admin/Homestay.aspx")
                + "?tim=" + HttpUtility.UrlEncode(txtTim.Text.Trim())
                + "&tt=" + ddlTrangThai.SelectedValue);
        }

        protected void btnXoa_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(hfMa.Value, out ma)) return;
            Session["ThongBaoHomestay"] = Service.Xoa(ma) ?? "Đã xóa homestay.";
        }

        private void HienThongBao(string noiDung)
        {
            if (string.IsNullOrEmpty(noiDung)) return;
            pnlToast.Visible = true;
            litToast.Text = HttpUtility.HtmlEncode(noiDung);
        }
    }
}
