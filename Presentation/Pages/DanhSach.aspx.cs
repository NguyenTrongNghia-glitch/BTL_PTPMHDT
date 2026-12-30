
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Application.DTOs;
using Application.DTOs.Homestays;
using Application.Interfaces.Services;
using Presentation.App_Start;

namespace Presentation.Pages
{
    public partial class DanhSach : Page
    {
        private Infrastructure.Data.DbContext _context;
        private IHomestayService _service;

        protected void Page_Load(object sender, EventArgs e)
        {
            _service = HomestayServiceFactory.Create(out _context);

            if (!IsPostBack)
            {
                NapDanhMuc();
                NapDuLieuTimKiem();
                HienThiHomestay();
            }
        }

        private void NapDanhMuc()
        {
            var danhMuc = _service.GetLoaiHomestays();

            ddlDanhMuc.Items.Clear();

            ddlDanhMuc.Items.Add(
                new ListItem("Tất cả danh mục", "")
            );

            ddlDanhMuc.DataSource = danhMuc;
            ddlDanhMuc.DataTextField = "TenLoai";
            ddlDanhMuc.DataValueField = "MaLoai";
            ddlDanhMuc.DataBind();

            ddlDanhMuc.Items.Insert(
                0,
                new ListItem("Tất cả danh mục", "")
            );
        }

        // Các nút danh mục, giữ nguyên điều kiện tìm kiếm khác
        protected string TaoTabDanhMuc()
        {
            var html = new System.Text.StringBuilder();
            string dangChon = Request.QueryString["maLoai"] ?? "";

            ThemTab(html, "", "Tất cả", dangChon);

            foreach (var loai in _service.GetLoaiHomestays())
            {
                ThemTab(html, loai.MaLoai.ToString(), loai.TenLoai, dangChon);
            }

            return html.ToString();
        }

        private void ThemTab(
            System.Text.StringBuilder html,
            string ma,
            string ten,
            string dangChon)
        {
            var thamSo = System.Web.HttpUtility.ParseQueryString(Request.QueryString.ToString());

            thamSo.Remove("page");
            thamSo.Remove("trang");
            thamSo["maLoai"] = ma;

            string url = ResolveUrl("~/Pages/DanhSach.aspx") + "?" + thamSo;

            html.AppendFormat(
                "<a class=\"category-tab{0}\" href=\"{1}\">{2}</a>",
                ma == dangChon ? " active" : "",
                Server.HtmlEncode(url),
                Server.HtmlEncode(ten));
        }

        private void NapDuLieuTimKiem()
        {
            txtTuKhoa.Text = Request.QueryString["tuKhoa"] ?? "";
            txtGiaTu.Text = Request.QueryString["giaTu"] ?? "";
            txtGiaDen.Text = Request.QueryString["giaDen"] ?? "";

            string maLoai = Request.QueryString["maLoai"];

            if (!string.IsNullOrEmpty(maLoai)
                && ddlDanhMuc.Items.FindByValue(maLoai) != null)
            {
                ddlDanhMuc.SelectedValue = maLoai;
            }
        }

        private void HienThiHomestay()
        {
            string tuKhoa = Request.QueryString["tuKhoa"];

            decimal? giaTu = ChuyenGia(
                Request.QueryString["giaTu"]
            );

            decimal? giaDen = ChuyenGia(
                Request.QueryString["giaDen"]
            );

            int maLoaiTam;
            int? maLoai = null;

            if (int.TryParse(
                Request.QueryString["maLoai"],
                out maLoaiTam)
                && maLoaiTam > 0)
            {
                maLoai = maLoaiTam;
            }

            List<HomestayListDto> danhSach =
                _service.Search(
                    tuKhoa,
                    maLoai,
                    giaTu,
                    giaDen
                );

            // Lọc theo số khách chọn ở trang chủ
            int soKhach;
            if (int.TryParse(Request.QueryString["soKhach"], out soKhach))
            {
                danhSach = danhSach.FindAll(x => x.SoLuongKhach >= soKhach);
            }

            var trang = PhanTrang<HomestayListDto>.Tao(
                danhSach,
                PhanTrangHelper.LayTrang(Request),
                9
            );

            rptHomestay.DataSource = trang.DuLieu;
            rptHomestay.DataBind();

            litPhanTrang.Text = PhanTrangHelper.TaoHtml(
                Request,
                trang.TrangHienTai,
                trang.TongSoTrang
            );

            lblSoLuong.Text =
                "Tìm thấy " + danhSach.Count + " Homestay";

            lblThongBao.Visible = danhSach.Count == 0;

            if (danhSach.Count == 0)
            {
                lblThongBao.Text =
                    "Không tìm thấy Homestay phù hợp. " +
                    "Bạn hãy thử thay đổi điều kiện tìm kiếm.";
            }
        }

        private decimal? ChuyenGia(string gia)
        {
            decimal ketQua;

            if (decimal.TryParse(
                gia,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out ketQua))
            {
                return ketQua;
            }

            return null;
        }

        protected string LayAnh(object duongDan)
        {
            string anh = Convert.ToString(duongDan);

            if (string.IsNullOrWhiteSpace(anh))
            {
                return "~/Images/no-image.png";
            }

            return anh;
        }

        protected void BtnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = Server.UrlEncode(
                txtTuKhoa.Text.Trim()
            );

            string giaTu = Server.UrlEncode(
                txtGiaTu.Text.Trim()
            );

            string giaDen = Server.UrlEncode(
                txtGiaDen.Text.Trim()
            );

            string maLoai = Server.UrlEncode(
                ddlDanhMuc.SelectedValue
            );

            string url = "~/Pages/DanhSach.aspx"
                + "?tuKhoa=" + tuKhoa
                + "&giaTu=" + giaTu
                + "&giaDen=" + giaDen
                + "&maLoai=" + maLoai
                + "&soKhach=" + Server.UrlEncode(Request.QueryString["soKhach"] ?? "");

            Response.Redirect(ResolveUrl(url));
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
