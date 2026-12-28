using System;
using System.Web.Script.Serialization;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;

namespace Presentation.Admin
{
    // Chỉ tài khoản có VaiTro = "Admin" mới vào được
    public partial class Dashboard : AdminRequiredPage
    {
        protected TongQuan Tq;
        protected string Json;

        protected void Page_Load(object sender, EventArgs e)
        {
            Infrastructure.Data.DbContext db = null;
            try
            {
                Tq = HomestayServiceFactory.CreateThongKeService(out db).LayTongQuan(DateTime.Now);
                Json = new JavaScriptSerializer().Serialize(new
                { ngay = Tq.TheoNgay, ten = Tq.TenTrangThai, so = Tq.SoTheoTrangThai });
                rptDon.DataSource = Tq.DonGanDay;
                rptDon.DataBind();
                rptYeuCau.DataSource = Tq.YeuCauCho;
                rptYeuCau.DataBind();
            }
            finally
            {
                if (db != null) db.Dispose();
            }
        }
    }
}
