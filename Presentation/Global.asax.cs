using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace Presentation
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        // Tài khoản bị khóa hoặc bị xóa thì mất phiên đăng nhập ngay ở lần tải trang kế tiếp
        void Application_PostAcquireRequestState(object sender, EventArgs e)
        {
            if (!(Context.Handler is System.Web.UI.Page)
                || Context.Session == null
                || Context.Session["MaNguoiDung"] == null)
            {
                return;
            }

            int ma = Convert.ToInt32(Context.Session["MaNguoiDung"]);

            using (var db = new Infrastructure.Data.DbContext())
            {
                if (!db.NguoiDungs.Any(x => x.MaNguoiDung == ma && x.TrangThai))
                    Context.Session.Clear();
            }
        }
    }
}