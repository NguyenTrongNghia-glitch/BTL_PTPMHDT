using System;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;

namespace Presentation.Admin
{
    // Chỉ tài khoản có VaiTro = "Admin" mới vào được
    public partial class TaiKhoan : AdminRequiredPage
    {
        private static readonly string[] CacTab = { "all", "KhachHang", "Admin", "active", "suspended" };

        private Infrastructure.Data.DbContext _db;
        private QuanTriTaiKhoanService _service;

        protected string Json = "[]";
        protected string ThongBao = "";

        private QuanTriTaiKhoanService Service
        {
            get { return _service ?? (_service = HomestayServiceFactory.CreateQuanTriTaiKhoanService(out _db)); }
        }

        private int MaAdmin
        {
            get { return Convert.ToInt32(Session["MaNguoiDung"]); }
        }

        protected override void OnInit(EventArgs e)
        {
            // Chống giả mạo yêu cầu khóa/xóa từ trang web khác
            ViewStateUserKey = Session.SessionID;
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            hfMa.Value = Request.QueryString["ma"] ?? "";
            hfTab.Value = Request.QueryString["tab"] ?? "all";
            hfTim.Value = Request.QueryString["tim"] ?? "";
        }

        protected override void OnPreRender(EventArgs e)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            Json = serializer.Serialize(Service.LayDanhSach());
            ThongBao = Session["ThongBaoTaiKhoan"] as string ?? "";
            Session.Remove("ThongBaoTaiKhoan");
            base.OnPreRender(e);
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_db != null) _db.Dispose();
            base.OnUnload(e);
        }

        protected void btnKhoa_Click(object sender, EventArgs e)
        {
            ThucHien(ma => Service.DatTrangThai(MaAdmin, ma, false));
        }

        protected void btnMoKhoa_Click(object sender, EventArgs e)
        {
            ThucHien(ma => Service.DatTrangThai(MaAdmin, ma, true));
        }

        protected void btnXoa_Click(object sender, EventArgs e)
        {
            ThucHien(ma => Service.Xoa(MaAdmin, ma));
        }

        // Chuyển hướng sau khi xử lý để F5 không gửi lại thao tác, giữ nguyên tab và ô tìm
        private void ThucHien(Func<int, string> thaoTac)
        {
            int ma;
            if (!int.TryParse(hfMa.Value, out ma)) return;

            Session["ThongBaoTaiKhoan"] = thaoTac(ma);

            string tab = CacTab.Contains(hfTab.Value) ? hfTab.Value : "all";

            Response.Redirect(ResolveUrl("~/Admin/TaiKhoan.aspx")
                + "?ma=" + ma
                + "&tab=" + tab
                + "&tim=" + HttpUtility.UrlEncode(hfTim.Value));
        }
    }
}
