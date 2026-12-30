
using System;
using System.Web.UI;

namespace Presentation.Security
{
    public abstract class RoleRequiredPage : Page
    {
        protected abstract string RequiredRole { get; }

        protected override void OnInit(EventArgs e)
        {
            // Chống giả mạo yêu cầu (CSRF): ViewState gắn với phiên đăng nhập
            if (Session["MaNguoiDung"] != null)
                ViewStateUserKey = Session.SessionID;

            base.OnInit(e);

            // Chưa đăng nhập
            if (Session["MaNguoiDung"] == null)
            {
                Session["ReturnUrl"] = Request.RawUrl;

                // true: dừng ngay, không cho Page_Load và sự kiện nút bấm chạy tiếp
                Response.Redirect(
                    ResolveUrl("~/Pages/TaiKhoan/DangNhap.aspx"),
                    true);
            }

            // RequiredRole = null nghĩa là chỉ cần đăng nhập
            if (RequiredRole != null && !string.Equals(
                Convert.ToString(Session["VaiTro"]),
                RequiredRole,
                StringComparison.OrdinalIgnoreCase))
            {
                Session["ThongBaoQuyen"] =
                    "Bạn không có quyền truy cập chức năng này.";

                Response.Redirect(ResolveUrl("~/Default.aspx"), true);
            }
        }
    }

    // Admin và khách hàng đều được truy cập, miễn là đã đăng nhập
    public class LoginRequiredPage : RoleRequiredPage
    {
        protected override string RequiredRole
        {
            get { return null; }
        }
    }

    // Chỉ Admin được truy cập
    public class AdminRequiredPage : RoleRequiredPage
    {
        protected override string RequiredRole
        {
            get { return "Admin"; }
        }
    }

    // Chỉ khách hàng được truy cập
    public class UserRequiredPage : RoleRequiredPage
    {
        protected override string RequiredRole
        {
            get { return "KhachHang"; }
        }
    }
}
