using System;
using System.Linq;
using System.Web.UI.WebControls;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;
using HS = Domain.Entities.Homestay;

namespace Presentation.Admin
{
    public partial class HomestaySua : AdminRequiredPage
    {
        private Infrastructure.Data.DbContext _db;
        private QuanTriHomestayService _service;

        private QuanTriHomestayService Service
        {
            get { return _service ?? (_service = HomestayServiceFactory.CreateQuanTriHomestayService(out _db)); }
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_db != null) _db.Dispose();
            base.OnUnload(e);
        }

        private int Ma
        {
            get { int ma; int.TryParse(Request.QueryString["id"], out ma); return ma; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            ddlLoai.DataSource = Service.LayLoai();
            ddlLoai.DataBind();
            cblTienNghi.DataSource = Service.LayTienNghi();
            cblTienNghi.DataBind();
            if (Ma == 0) return;

            HS h = Service.Lay(Ma);
            if (h == null) { Response.Redirect("Homestay.aspx"); return; }
            txtTen.Text = h.TenHomestay;
            ddlLoai.SelectedValue = h.MaLoai.ToString();
            txtDiaChi.Text = h.DiaChi;
            txtKhuVuc.Text = h.KhuVuc;
            txtGia.Text = h.GiaMoiDem.ToString("0");
            txtKhach.Text = h.SoLuongKhach.ToString();
            txtNgu.Text = h.SoPhongNgu.ToString();
            txtTam.Text = h.SoPhongTam.ToString();
            txtMoTa.Text = h.MoTa;
            chkHoatDong.Checked = h.TrangThai;

            foreach (ListItem muc in cblTienNghi.Items)
                muc.Selected = h.HomestayTienNghis.Any(x => x.MaTienNghi.ToString() == muc.Value);

            var a = h.HinhAnhs.OrderByDescending(x => x.AnhDaiDien).FirstOrDefault();
            if (a != null) { imgCu.ImageUrl = a.DuongDanAnh; imgCu.Visible = true; }
            rblNguon.Items.Insert(0, new ListItem("Giữ ảnh cũ", "giu"));
            rblNguon.SelectedValue = "giu";
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            decimal gia; int loai, khach, ngu, tam;
            if (!decimal.TryParse(txtGia.Text, out gia) || !int.TryParse(ddlLoai.SelectedValue, out loai)
                || !int.TryParse(txtKhach.Text, out khach) || !int.TryParse(txtNgu.Text, out ngu)
                || !int.TryParse(txtTam.Text, out tam))
            {
                lblLoi.Text = "Vui lòng chọn loại và nhập đúng các ô số.";
                return;
            }

            // Chỉ lấy đúng một nguồn ảnh đang chọn
            string link = null;
            byte[] anh = null;
            if (rblNguon.SelectedValue == "link") link = txtLink.Text.Trim();
            if (rblNguon.SelectedValue == "file")
            {
                if (!fuAnh.HasFile) { lblLoi.Text = "Vui lòng chọn file ảnh."; return; }
                anh = fuAnh.FileBytes;
            }

            var h = new HS
            {
                MaHomestay = Ma,
                MaLoai = loai,
                TenHomestay = txtTen.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                KhuVuc = txtKhuVuc.Text.Trim(),
                MoTa = txtMoTa.Text.Trim(),
                GiaMoiDem = gia,
                SoLuongKhach = khach,
                SoPhongNgu = ngu,
                SoPhongTam = tam,
                TrangThai = chkHoatDong.Checked
            };
            var tienNghi = cblTienNghi.Items.Cast<ListItem>()
                .Where(x => x.Selected)
                .Select(x => int.Parse(x.Value))
                .ToList();
            string loi = Service.Luu(h, link, anh, tienNghi);
            if (loi != null) { lblLoi.Text = loi; return; }
            Session["ThongBaoHomestay"] = "Đã lưu homestay.";
            Response.Redirect("Homestay.aspx");
        }
    }
}
