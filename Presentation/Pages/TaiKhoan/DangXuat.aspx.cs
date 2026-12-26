using System;
using System.Web.UI;

namespace Presentation.Pages.TaiKhoan
{
    public partial class DangXuat : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect(
                ResolveUrl("~/Default.aspx"),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}