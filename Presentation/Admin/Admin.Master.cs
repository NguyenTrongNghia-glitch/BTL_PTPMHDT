using System;
using System.IO;
using System.Web.UI;

namespace Presentation.Admin
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        // Tô đậm mục menu của trang đang mở
        protected string MucDangChon(string trang)
        {
            string hienTai = Path.GetFileNameWithoutExtension(Request.Path);

            return string.Equals(hienTai, trang, StringComparison.OrdinalIgnoreCase)
                ? "on"
                : "";
        }
    }
}
