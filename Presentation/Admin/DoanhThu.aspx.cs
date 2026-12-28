using System;
using System.Web.Script.Serialization;
using Presentation.App_Start;
using Presentation.Security;

namespace Presentation.Admin
{
    // Chỉ tài khoản có VaiTro = "Admin" mới vào được
    public partial class DoanhThu : AdminRequiredPage
    {
        protected string Json = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            Infrastructure.Data.DbContext db = null;

            try
            {
                var don = HomestayServiceFactory
                    .CreateDoanhThuService(out db)
                    .LayDonDaThanhToan();

                if (don == null)
                {
                    Json = "[]";
                }
                else
                {
                    Json = new JavaScriptSerializer().Serialize(don);
                }
            }
            finally
            {
                if (db != null)
                    db.Dispose();
            }
        }
    }
}
