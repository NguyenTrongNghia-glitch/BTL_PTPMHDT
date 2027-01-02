using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Application.DTOs;
using Application.DTOs.Admin;
using Application.Interfaces.Services;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;

namespace Presentation.Admin
{
    public partial class HoaDon : AdminRequiredPage
    {
        private const int SoMoiTrang = 10;
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
        private Infrastructure.Data.DbContext _db;

        // Bộ lọc nằm trên địa chỉ để chuyển trang không bị mất
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            txtTim.Text = Request.QueryString["q"] ?? "";
            txtTu.Text = Request.QueryString["tu"] ?? "";
            txtDen.Text = Request.QueryString["den"] ?? "";
            Chon(ddlPhuongThuc, Request.QueryString["pt"]);
            Chon(ddlTrangThai, Request.QueryString["tt"]);
        }

        protected void BtnLoc_Click(object sender, EventArgs e)
        {
            var thamSo = HttpUtility.ParseQueryString("");
            if (txtTim.Text.Trim().Length > 0) thamSo["q"] = txtTim.Text.Trim();
            if (txtTu.Text.Length > 0) thamSo["tu"] = txtTu.Text;
            if (txtDen.Text.Length > 0) thamSo["den"] = txtDen.Text;
            if (ddlPhuongThuc.SelectedValue.Length > 0) thamSo["pt"] = ddlPhuongThuc.SelectedValue;
            if (ddlTrangThai.SelectedValue.Length > 0) thamSo["tt"] = ddlTrangThai.SelectedValue;

            // Không kèm "trang" nên kết quả lọc bắt đầu từ trang 1
            Response.Redirect(ResolveUrl("~/Admin/HoaDon.aspx") + "?" + thamSo);
        }

        private static void Chon(DropDownList ddl, string giaTri)
        {
            if (giaTri != null && ddl.Items.FindByValue(giaTri) != null) ddl.SelectedValue = giaTri;
        }

        private List<HoaDonDto> TatCa()
        {
            using (var db = new Infrastructure.Data.DbContext())
            {
                return new HoaDonService(new Infrastructure.Repositories.QuanTriDonRepository(db)).LayTatCa();
            }
        }

        private List<HoaDonDto> DaLoc(IEnumerable<HoaDonDto> ds)
        {
            return HoaDonService.Loc(ds, txtTim.Text, ddlPhuongThuc.SelectedValue, ddlTrangThai.SelectedValue,
                Ngay(txtTu.Text), Ngay(txtDen.Text));
        }

        // Chạy sau các nút bấm nên số liệu luôn mới
        protected override void OnPreRender(EventArgs e)
        {
            List<HoaDonDto> tatCa = TatCa();
            List<HoaDonDto> ds = DaLoc(tatCa);

            litTong.Text = tatCa.Count.ToString();
            litDaTra.Text = tatCa.Count(x => x.TrangThai == HoaDonService.DaThanhToan).ToString();
            litCho.Text = tatCa.Count(x => x.TrangThai == HoaDonService.ChoXacNhan).ToString();
            litHoan.Text = tatCa.Count(x => x.TrangThai == HoaDonService.DaHoanTien).ToString();

            var trang = PhanTrang<HoaDonDto>.Tao(ds, PhanTrangHelper.LayTrang(Request), SoMoiTrang);
            HoaDonDto chon = ds.FirstOrDefault(x => x.MaDon.ToString() == hfMa.Value) ?? trang.DuLieu.FirstOrDefault();
            hfMa.Value = chon == null ? "" : chon.MaDon.ToString();

            rptHoaDon.DataSource = trang.DuLieu;
            rptHoaDon.DataBind();
            litPhanTrang.Text = PhanTrangHelper.TaoHtml(Request, trang.TrangHienTai, trang.TongSoTrang);
            pnlTrong.Visible = ds.Count == 0;
            HienChiTiet(chon);
            base.OnPreRender(e);
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_db != null) _db.Dispose();
            base.OnUnload(e);
        }

        private void HienChiTiet(HoaDonDto h)
        {
            pnlChiTiet.Visible = h != null;
            if (h == null) return;

            litMaHd.Text = h.MaHoaDon;
            litPhu.Text = "Đơn #" + h.MaDon + " · Ngày " + h.Ngay.ToString("dd/MM/yyyy");
            lblTrangThai.Text = h.TrangThai;
            lblTrangThai.CssClass = "px-2.5 py-1 rounded-full text-xs font-bold " + Mau(h.TrangThai);
            litKhach.Text = h.TenKhach + " (" + h.SoDienThoai + ")";
            litPhong.Text = h.TenHomestay + " · " + h.NgayNhanPhong.ToString("dd/MM/yyyy") + " → " + h.NgayTraPhong.ToString("dd/MM/yyyy");
            litDem.Text = "Tiền phòng (" + h.SoDem + " đêm)";
            litGoc.Text = Tien(h.TienGoc);
            litMaGiam.Text = h.MaCode.Length > 0 ? "Giảm giá (" + h.MaCode + ")" : "Giảm giá";
            litGiam.Text = "- " + Tien(h.TienGiam);
            litTongTien.Text = Tien(h.TongTien);
            litDaThu.Text = Tien(h.DaThu);
            litConLai.Text = Tien(h.ConLai);
            btnNhanCoc.Visible = h.CoTheNhanCoc;
            btnThuNot.Visible = h.CoTheThuNot;
        }

        protected void ChonHoaDon(object source, RepeaterCommandEventArgs e)
        {
            hfMa.Value = Convert.ToString(e.CommandArgument);
        }

        // Dùng đúng hàm của trang Đơn đặt phòng để quy tắc giống nhau
        protected void BtnNhanCoc_Click(object sender, EventArgs e)
        {
            XuLy((s, ma) => s.XacNhan(ma));
        }

        protected void BtnThuNot_Click(object sender, EventArgs e)
        {
            XuLy((s, ma) => s.GhiNhanDaThanhToan(ma));
        }

        private void XuLy(Func<IQuanTriDonService, int, string> viec)
        {
            int ma;
            if (!int.TryParse(hfMa.Value, out ma)) return;

            var service = HomestayServiceFactory.CreateQuanTriDonService(out _db);
            pnlThongBao.Visible = true;
            litThongBao.Text = viec(service, ma);
        }

        protected void BtnCsv_Click(object sender, EventArgs e)
        {
            var csv = new StringBuilder("Mã HĐ,Mã đơn,Khách,Homestay,Tiền gốc,Giảm,Tổng tiền,Đã thu,Còn lại,Phương thức,Ngày,Trạng thái\r\n");

            foreach (HoaDonDto h in DaLoc(TatCa()))
            {
                csv.Append(string.Join(",", new[]
                {
                    O(h.MaHoaDon), h.MaDon.ToString(), O(h.TenKhach), O(h.TenHomestay),
                    h.TienGoc.ToString("0", CultureInfo.InvariantCulture),
                    h.TienGiam.ToString("0", CultureInfo.InvariantCulture),
                    h.TongTien.ToString("0", CultureInfo.InvariantCulture),
                    h.DaThu.ToString("0", CultureInfo.InvariantCulture),
                    h.ConLai.ToString("0", CultureInfo.InvariantCulture),
                    O(h.PhuongThuc), h.Ngay.ToString("yyyy-MM-dd"), O(h.TrangThai)
                })).Append("\r\n");
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.ContentEncoding = Encoding.UTF8;
            Response.AddHeader("Content-Disposition", "attachment; filename=hoa_don_homestay.csv");
            Response.BinaryWrite(Encoding.UTF8.GetPreamble());
            Response.Write(csv.ToString());
            Response.End();
        }

        // Bọc ô CSV, chặn công thức Excel
        private static string O(string chu)
        {
            chu = chu ?? "";
            if (chu.Length > 0 && "=+-@".IndexOf(chu[0]) >= 0) chu = "'" + chu;
            return "\"" + chu.Replace("\"", "\"\"") + "\"";
        }

        private static DateTime? Ngay(string chu)
        {
            DateTime ngay;
            return DateTime.TryParse(chu, out ngay) ? ngay : (DateTime?)null;
        }

        protected string Tien(object giaTri)
        {
            return Convert.ToDecimal(giaTri).ToString("N0", Vi) + " đ";
        }

        protected string Mau(object trangThai)
        {
            switch (Convert.ToString(trangThai))
            {
                case HoaDonService.DaThanhToan: return "bg-emerald-100 text-emerald-700";
                case HoaDonService.ChoXacNhan: return "bg-amber-100 text-amber-700";
                case HoaDonService.DaDatCoc: return "bg-brand-light text-brand";
                case HoaDonService.DaHoanTien: return "bg-rose-100 text-rose-700";
                default: return "bg-slate-200 text-slate-700";
            }
        }
    }
}
