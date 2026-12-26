
using System;
using System.Web.UI;

namespace Presentation.Security
{
    public abstract class RoleRequiredPage : Page
    {
        protected abstract string RequiredRole { get; }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            // Kiểm tra đăng nhập
            if (Session["MaNguoiDung"] == null)
            {
                Session["ReturnUrl"] = Request.RawUrl;

                Response.Redirect(
                    ResolveUrl("~/Pages/TaiKhoan/DangNhap.aspx"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // Kiểm tra vai trò
            string vaiTro = Convert.ToString(Session["VaiTro"]);

            if (!string.Equals(
                vaiTro,
                RequiredRole,
                StringComparison.OrdinalIgnoreCase))
            {
                Session["ThongBaoQuyen"] =
                    "Bạn không có quyền truy cập chức năng này.";

                Response.Redirect(
                    ResolveUrl("~/Default.aspx"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
            }
        }
    }

    public class AdminRequiredPage : RoleRequiredPage
    {
        protected override string RequiredRole
        {
            get { return "Admin"; }
        }
    }

    public class UserRequiredPage : RoleRequiredPage
    {
        protected override string RequiredRole
        {
            get { return "KhachHang"; }
        }
    }
}
