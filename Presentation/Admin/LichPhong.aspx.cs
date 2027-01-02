using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Application.Constants;
using Application.DTOs;
using Application.Services;
using Domain.Entities;
using Presentation.App_Start;
using Presentation.Security;
using HS = Domain.Entities.Homestay;
using Don = Domain.Entities.DonDatPhong;

namespace Presentation.Admin
{
    // Bộ lọc, trang và ô đang chọn đều nằm trên địa chỉ nên F5 hay quay lại không mất
    public partial class LichPhong : AdminRequiredPage
    {
        private const int SoNgay = 14;
        private const int SoMoiTrang = 5;
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        private Infrastructure.Data.DbContext _db;
        private LichPhongService _service;

        private LichPhongService Service
        {
            get { return _service ?? (_service = HomestayServiceFactory.CreateLichPhongService(out _db)); }
        }

        protected override void OnInit(EventArgs e)
        {
            // Chống giả mạo yêu cầu khóa/mở khóa từ trang web khác
            ViewStateUserKey = Session.SessionID;
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            List<HS> tatCa = Service.LayHomestay();

            ddlLoai.Items.Add(new ListItem("Mọi loại", "0"));
            foreach (var loai in tatCa.Where(x => x.LoaiHomestay != null).Select(x => x.LoaiHomestay)
                .GroupBy(x => x.MaLoai).Select(g => g.First()).OrderBy(x => x.TenLoai))
                ddlLoai.Items.Add(new ListItem(loai.TenLoai, loai.MaLoai.ToString()));

            ddlKhuVuc.Items.Add(new ListItem("Mọi khu vực", ""));
            foreach (string kv in tatCa.Select(x => x.KhuVuc).Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct().OrderBy(x => x))
                ddlKhuVuc.Items.Add(kv);

            txtTim.Text = Request.QueryString["q"] ?? "";
            Chon(ddlLoai, Request.QueryString["loai"]);
            Chon(ddlKhuVuc, Request.QueryString["kv"]);
            txtTrongTu.Text = ChuoiNgay(Ngay(Request.QueryString["tu"]));
            txtTrongDen.Text = ChuoiNgay(Ngay(Request.QueryString["den"]));
            txtXemTu.Text = ChuoiNgay(NgayDauLuoi());

            if (Session["ThongBaoLichPhong"] != null)
            {
                pnlThongBao.Visible = true;
                litThongBao.Text = (string)Session["ThongBaoLichPhong"];
                Session.Remove("ThongBaoLichPhong");
            }

            Nap(tatCa);
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_db != null) _db.Dispose();
            base.OnUnload(e);
        }

        // Ngày đầu tiên của lưới: theo ô "Xem lịch từ", nếu không thì ngày đang tìm, cuối cùng là hôm nay
        private DateTime NgayDauLuoi()
        {
            return Ngay(Request.QueryString["xem"]) ?? Ngay(Request.QueryString["tu"]) ?? DateTime.Today;
        }

        private void Nap(List<HS> tatCa)
        {
            var loc = new BoLocLichPhong
            {
                TuKhoa = Request.QueryString["q"],
                MaLoai = So(Request.QueryString["loai"]),
                KhuVuc = Request.QueryString["kv"],
                TrongTu = Ngay(Request.QueryString["tu"]),
                TrongDen = Ngay(Request.QueryString["den"])
            };

            var trang = PhanTrang<HS>.Tao(
                Service.Loc(tatCa, loc), PhanTrangHelper.LayTrang(Request), SoMoiTrang);

            DateTime dau = NgayDauLuoi();
            DateTime het = dau.AddDays(SoNgay);
            List<Don> don = Service.LayDon(dau, het);
            List<KhoaPhong> khoa = Service.LayKhoa(dau, het);

            litDem.Text = "Hiển thị " + trang.DuLieu.Count + "/" + trang.TongSoMuc + " homestay · "
                + dau.ToString("dd/MM/yyyy") + " – " + het.AddDays(-1).ToString("dd/MM/yyyy");
            litLuoi.Text = trang.TongSoMuc == 0
                ? "<p>Không có homestay phù hợp.</p>"
                : VeLuoi(trang.DuLieu, dau, don, khoa);
            litPhanTrang.Text = PhanTrangHelper.TaoHtml(Request, trang.TrangHienTai, trang.TongSoTrang);

            lnkTruoc.NavigateUrl = DiaChi("xem", ChuoiNgay(dau.AddDays(-SoNgay)), "chon", null, "ngay", null);
            lnkSau.NavigateUrl = DiaChi("xem", ChuoiNgay(het), "chon", null, "ngay", null);
            lnkHomNay.NavigateUrl = DiaChi("xem", ChuoiNgay(DateTime.Today), "chon", null, "ngay", null);

            HienChiTiet(tatCa);
        }

        private string VeLuoi(List<HS> ds, DateTime dau, List<Don> don, List<KhoaPhong> khoa)
        {
            var html = new StringBuilder("<table class=\"lp-bang\"><tr><th class=\"lp-ten\">Homestay</th>");

            for (int i = 0; i < SoNgay; i++)
                html.Append("<th>").Append(dau.AddDays(i).ToString("dd/MM")).Append("</th>");
            html.Append("</tr>");

            foreach (HS h in ds)
            {
                html.Append("<tr><td class=\"lp-ten\"><b>").Append(Server.HtmlEncode(h.TenHomestay))
                    .Append("</b><small>").Append(h.GiaMoiDem.ToString("N0", Vi)).Append(" đ/đêm")
                    .Append(h.TrangThai ? "" : " · Tạm ngừng").Append("</small></td>");

                for (int i = 0; i < SoNgay; i++)
                {
                    DateTime ngay = dau.AddDays(i);
                    Don d = DonTai(don, h.MaHomestay, ngay);
                    KhoaPhong k = KhoaTai(khoa, h.MaHomestay, ngay);
                    string lop = "", chu = "+", ghiChu = "Trống - bấm để khóa";

                    if (d != null)
                    {
                        lop = d.TrangThai == MaTrangThai.DonChoXacNhan ? " cho"
                            : d.TrangThai == MaTrangThai.DonDaHoanThanh ? " xong" : " xn";
                        chu = "#" + d.MaDonDatPhong;
                        ghiChu = (d.NguoiDung == null ? "" : d.NguoiDung.HoTen) + " - " + d.TrangThai;
                    }
                    else if (k != null)
                    {
                        lop = " khoa";
                        chu = "Khóa";
                        ghiChu = k.LyDo;
                    }
                    else if (ngay < DateTime.Today)
                    {
                        html.Append("<td><span class=\"lp-o\">-</span></td>");
                        continue;
                    }

                    if (Request.QueryString["chon"] == h.MaHomestay.ToString()
                        && Request.QueryString["ngay"] == ChuoiNgay(ngay))
                        lop += " chon";

                    html.Append("<td><a class=\"lp-o").Append(lop).Append("\" href=\"")
                        .Append(HttpUtility.HtmlAttributeEncode(
                            DiaChi("chon", h.MaHomestay.ToString(), "ngay", ChuoiNgay(ngay))))
                        .Append("\" title=\"").Append(HttpUtility.HtmlAttributeEncode(ghiChu)).Append("\">")
                        .Append(chu).Append("</a></td>");
                }

                html.Append("</tr>");
            }

            return html.Append("</table>").ToString();
        }

        // Khung chi tiết của ô vừa bấm
        private void HienChiTiet(List<HS> tatCa)
        {
            HS h = tatCa.FirstOrDefault(x => x.MaHomestay == So(Request.QueryString["chon"]));
            DateTime? chon = Ngay(Request.QueryString["ngay"]);
            if (h == null || chon == null) return;

            DateTime ngay = chon.Value;
            Don d = DonTai(Service.LayDon(ngay, ngay.AddDays(1)), h.MaHomestay, ngay);
            KhoaPhong k = KhoaTai(Service.LayKhoa(ngay, ngay.AddDays(1)), h.MaHomestay, ngay);

            pnlChiTiet.Visible = d != null || k != null || ngay >= DateTime.Today;
            pnlDon.Visible = d != null;
            pnlKhoa.Visible = d == null && k != null;
            pnlTrongPhong.Visible = d == null && k == null;
            litChon.Text = h.TenHomestay + " · " + ngay.ToString("dd/MM/yyyy");
            lnkDong.NavigateUrl = DiaChi("chon", null, "ngay", null);

            if (d != null)
            {
                litDon.Text = "<span>Đơn #" + d.MaDonDatPhong + " · "
                    + Server.HtmlEncode(d.NguoiDung == null ? "" : d.NguoiDung.HoTen) + " · "
                    + d.NgayNhanPhong.ToString("dd/MM/yyyy") + " → " + d.NgayTraPhong.ToString("dd/MM/yyyy")
                    + " · " + Server.HtmlEncode(d.TrangThai) + "</span><a class=\"lp-nut chinh\" href=\""
                    + ResolveUrl("~/Admin/DonDatPhong.aspx") + "?ma=" + d.MaDonDatPhong + "\">Mở đơn</a>";
            }
            else if (k != null)
            {
                litKhoa.Text = "Khóa từ " + k.TuNgay.ToString("dd/MM/yyyy") + " đến hết "
                    + k.DenNgay.AddDays(-1).ToString("dd/MM/yyyy") + " · " + k.LyDo;
                btnMoKhoa.CommandArgument = k.MaKhoa.ToString();
            }
            else
            {
                txtKhoaTu.Text = ChuoiNgay(ngay);
                txtKhoaDen.Text = ChuoiNgay(ngay);
                txtLyDo.Text = "Bảo trì, vệ sinh phòng";
            }
        }

        protected void BtnTim_Click(object sender, EventArgs e)
        {
            var thamSo = HttpUtility.ParseQueryString("");
            Them(thamSo, "q", txtTim.Text.Trim());
            Them(thamSo, "loai", ddlLoai.SelectedValue == "0" ? "" : ddlLoai.SelectedValue);
            Them(thamSo, "kv", ddlKhuVuc.SelectedValue);
            Them(thamSo, "tu", txtTrongTu.Text);
            Them(thamSo, "den", txtTrongDen.Text);

            // Đổi ngày tìm thì lưới nhảy theo ngày đó, trừ khi ô "Xem lịch từ" cũng vừa được sửa
            bool doiNgayTim = txtTrongTu.Text != ChuoiNgay(Ngay(Request.QueryString["tu"]));
            bool doiNgayXem = txtXemTu.Text != ChuoiNgay(NgayDauLuoi());
            if (doiNgayXem || !doiNgayTim) Them(thamSo, "xem", txtXemTu.Text);

            Response.Redirect(ResolveUrl("~/Admin/LichPhong.aspx") + "?" + thamSo);
        }

        protected void BtnKhoa_Click(object sender, EventArgs e)
        {
            DateTime? tu = Ngay(txtKhoaTu.Text), den = Ngay(txtKhoaDen.Text);

            string loi = tu == null || den == null
                ? "Vui lòng chọn ngày khóa."
                : Service.Khoa(So(Request.QueryString["chon"]), tu.Value, den.Value, txtLyDo.Text, DateTime.Today);

            QuayLai(loi ?? "Đã khóa phòng.");
        }

        protected void BtnMoKhoa_Click(object sender, EventArgs e)
        {
            QuayLai(Service.MoKhoa(So(btnMoKhoa.CommandArgument)));
        }

        // Chuyển hướng sau khi xử lý để F5 không gửi lại thao tác
        private void QuayLai(string thongBao)
        {
            Session["ThongBaoLichPhong"] = thongBao;
            Response.Redirect(DiaChi("chon", null, "ngay", null));
        }

        // Địa chỉ hiện tại với vài tham số được đổi (null = bỏ)
        private string DiaChi(params string[] cap)
        {
            var thamSo = HttpUtility.ParseQueryString(Request.Url.Query);

            for (int i = 0; i < cap.Length; i += 2)
            {
                if (cap[i + 1] == null) thamSo.Remove(cap[i]);
                else thamSo[cap[i]] = cap[i + 1];
            }

            return ResolveUrl("~/Admin/LichPhong.aspx") + "?" + thamSo;
        }

        private static Don DonTai(List<Don> ds, int maHomestay, DateTime ngay)
        {
            return ds.FirstOrDefault(x => x.MaHomestay == maHomestay
                && ngay >= x.NgayNhanPhong.Date && ngay < x.NgayTraPhong.Date);
        }

        private static KhoaPhong KhoaTai(List<KhoaPhong> ds, int maHomestay, DateTime ngay)
        {
            return ds.FirstOrDefault(x => x.MaHomestay == maHomestay
                && ngay >= x.TuNgay.Date && ngay < x.DenNgay.Date);
        }

        private static void Them(NameValueCollection thamSo, string ten, string giaTri)
        {
            if (!string.IsNullOrEmpty(giaTri)) thamSo[ten] = giaTri;
        }

        private static void Chon(DropDownList ddl, string giaTri)
        {
            if (giaTri != null && ddl.Items.FindByValue(giaTri) != null) ddl.SelectedValue = giaTri;
        }

        private static int So(string chu)
        {
            int so;
            return int.TryParse(chu, out so) ? so : 0;
        }

        private static DateTime? Ngay(string chu)
        {
            DateTime ngay;
            return DateTime.TryParseExact(chu, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngay)
                && ngay.Year >= 2000 && ngay.Year <= 2100
                    ? ngay
                    : (DateTime?)null;
        }

        private static string ChuoiNgay(DateTime? ngay)
        {
            return ngay.HasValue ? ngay.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "";
        }
    }
}
