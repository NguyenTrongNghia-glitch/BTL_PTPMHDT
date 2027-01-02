using System;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using Application.DTOs;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;
using Ma = Domain.Entities.MaGiamGia;

namespace Presentation.Admin
{
    public partial class MaGiamGia : AdminRequiredPage
    {
        private const int SoThe = 5;
        private const int SoMoiTrang = 10;
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
        private Infrastructure.Data.DbContext _db;
        private MaGiamGiaService _service;

        private MaGiamGiaService Service
        {
            get { return _service ?? (_service = HomestayServiceFactory.CreateMaGiamGiaService(out _db)); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) XoaForm();
        }

        // Chạy sau các nút bấm nên danh sách luôn mới
        protected override void OnPreRender(EventArgs e)
        {
            var ds = Service.LayDanhSach();
            // Danh sách đã xếp mã mới nhất lên đầu
            rptThe.DataSource = ds.Take(SoThe).ToList();
            rptThe.DataBind();

            var trang = PhanTrang<MaGiamGiaDong>.Tao(ds, PhanTrangHelper.LayTrang(Request), SoMoiTrang);
            rptBang.DataSource = trang.DuLieu;
            rptBang.DataBind();
            litPhanTrang.Text = PhanTrangHelper.TaoHtml(Request, trang.TrangHienTai, trang.TongSoTrang);
            pnlTrong.Visible = ds.Count == 0;

            bool dangSua = hfSua.Value.Length > 0;
            litTieuDeForm.Text = dangSua ? "Sửa mã giảm giá" : "Thêm mã giảm giá mới";
            btnLuu.Text = dangSua ? "Lưu thay đổi" : "+ Thêm mã";
            btnHuySua.Visible = dangSua;
            base.OnPreRender(e);
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_db != null) _db.Dispose();
            base.OnUnload(e);
        }

        protected void Lenh(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "BatTat") ThongBao(Service.BatTat(id));
            else if (e.CommandName == "Xoa")
            {
                ThongBao(Service.Xoa(id));
                XoaForm();
            }
            else if (e.CommandName == "Sua")
            {
                Ma m = Service.Lay(id);
                if (m == null) return;

                hfSua.Value = m.MaGiam.ToString();
                txtCode.Text = m.MaCode;
                ddlLoai.SelectedValue = m.Loai;
                txtMuc.Text = m.MucGiam.ToString("0.##", CultureInfo.InvariantCulture);
                txtToiDa.Text = m.GiamToiDa.HasValue ? m.GiamToiDa.Value.ToString("0", CultureInfo.InvariantCulture) : "";
                txtToiThieu.Text = m.DonToiThieu.ToString("0", CultureInfo.InvariantCulture);
                txtTu.Text = m.NgayBatDau.ToString("yyyy-MM-dd");
                txtDen.Text = m.NgayKetThuc.ToString("yyyy-MM-dd");
                txtSoLuot.Text = m.SoLuot.ToString();
            }
        }

        protected void BtnLuu_Click(object sender, EventArgs e)
        {
            decimal muc, toiThieu, toiDa = 0;
            int soLuot, id;
            DateTime tu, den;

            if (!So(txtMuc.Text, out muc) || !So(txtToiThieu.Text, out toiThieu)
                || (txtToiDa.Text.Length > 0 && !So(txtToiDa.Text, out toiDa))
                || !int.TryParse(txtSoLuot.Text, out soLuot)
                || !DateTime.TryParse(txtTu.Text, out tu) || !DateTime.TryParse(txtDen.Text, out den))
            {
                ThongBao("Vui lòng nhập đủ và đúng các ô (chỉ ô Tối đa được để trống).");
                return;
            }

            int.TryParse(hfSua.Value, out id);

            string loi = Service.Luu(new Ma
            {
                MaGiam = id,
                MaCode = txtCode.Text,
                Loai = ddlLoai.SelectedValue,
                MucGiam = muc,
                GiamToiDa = txtToiDa.Text.Length > 0 ? toiDa : (decimal?)null,
                DonToiThieu = toiThieu,
                NgayBatDau = tu,
                NgayKetThuc = den,
                SoLuot = soLuot
            });

            ThongBao(loi ?? "Đã lưu mã giảm giá.");
            if (loi == null) XoaForm();
        }

        protected void BtnHuySua_Click(object sender, EventArgs e)
        {
            XoaForm();
        }

        protected void BtnThu_Click(object sender, EventArgs e)
        {
            decimal tien, giam;
            if (!So(txtThuTien.Text, out tien)) tien = 0;

            string loi = Service.XemTruoc(txtThuMa.Text, 0, tien, out giam);

            lblThu.Visible = true;
            lblThu.CssClass = loi == null
                ? "block bg-emerald-50 border border-emerald-200 rounded-xl p-3 font-semibold text-emerald-700"
                : "block bg-rose-50 border border-rose-200 rounded-xl p-2.5 font-semibold text-rose-700";
            lblThu.Text = Server.HtmlEncode(loi ?? "Giảm " + Tien(giam) + ", còn phải trả " + Tien(tien - giam) + ".");
        }

        private void XoaForm()
        {
            hfSua.Value = "";
            txtCode.Text = "";
            ddlLoai.SelectedIndex = 0;
            txtMuc.Text = "10";
            txtToiDa.Text = "300000";
            txtToiThieu.Text = "1000000";
            txtTu.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtDen.Text = DateTime.Today.AddMonths(3).ToString("yyyy-MM-dd");
            txtSoLuot.Text = "30";
        }

        private void ThongBao(string noiDung)
        {
            pnlThongBao.Visible = true;
            litThongBao.Text = noiDung;
        }

        private static bool So(string chu, out decimal so)
        {
            return decimal.TryParse(chu, NumberStyles.Number, CultureInfo.InvariantCulture, out so);
        }

        protected string Tien(object giaTri)
        {
            return Convert.ToDecimal(giaTri).ToString("N0", Vi) + " đ";
        }

        protected string MucDayDu(object item)
        {
            Ma m = ((MaGiamGiaDong)item).Ma;
            return m.Loai == QuyTacMaGiam.PhanTram ? m.MucGiam.ToString("0.##", Vi) + "%" : Tien(m.MucGiam);
        }

        protected string MucNgan(object item)
        {
            Ma m = ((MaGiamGiaDong)item).Ma;
            return m.Loai == QuyTacMaGiam.PhanTram
                ? m.MucGiam.ToString("0.##", Vi) + "%"
                : (m.MucGiam / 1000).ToString("0.#", Vi) + "K";
        }

        protected string CongTac(object bat)
        {
            return (bool)bat ? "cong-tac bat" : "cong-tac";
        }
    }
}
