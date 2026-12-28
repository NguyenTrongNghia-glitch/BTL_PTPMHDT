using System;
using System.Linq;
using System.Web.UI.WebControls;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;
using HS = Domain.Entities.Homestay;

namespace Presentation.Admin
{
    public partial class Homestay : AdminRequiredPage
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Nap();
        }

        private void Nap()
        {
            rpt.DataSource = Service.LayTatCa();
            rpt.DataBind();
        }

        protected string Anh(object item)
        {
            var a = ((HS)item).HinhAnhs.OrderByDescending(x => x.AnhDaiDien).FirstOrDefault();
            return a == null ? "" : ResolveUrl(a.DuongDanAnh);
        }

        protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "xoa") return;
            lblLoi.Text = Service.Xoa(Convert.ToInt32(e.CommandArgument)) ?? "Đã xóa.";
            Nap();
        }
    }
}
