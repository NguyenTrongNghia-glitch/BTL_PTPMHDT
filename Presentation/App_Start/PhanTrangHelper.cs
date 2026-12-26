using System;
using System.Text;
using System.Web;

namespace Presentation.App_Start
{
    public static class PhanTrangHelper
    {
        // Đọc số trang từ ?trang=
        public static int LayTrang(HttpRequest request)
        {
            int trang;

            return int.TryParse(request.QueryString["trang"], out trang)
                && trang > 0
                    ? trang
                    : 1;
        }

        // Tạo thanh phân trang, giữ nguyên các tham số tìm kiếm khác
        public static string TaoHtml(
            HttpRequest request,
            int trangHienTai,
            int tongSoTrang)
        {
            if (tongSoTrang <= 1)
                return "";

            var html = new StringBuilder("<nav class=\"pager-bar\">");

            if (trangHienTai > 1)
                ThemLienKet(html, request, trangHienTai - 1, "‹ Trước", false);

            for (int i = 1; i <= tongSoTrang; i++)
            {
                ThemLienKet(html, request, i, i.ToString(), i == trangHienTai);
            }

            if (trangHienTai < tongSoTrang)
                ThemLienKet(html, request, trangHienTai + 1, "Sau ›", false);

            return html.Append("</nav>").ToString();
        }

        private static void ThemLienKet(
            StringBuilder html,
            HttpRequest request,
            int trang,
            string chu,
            bool dangChon)
        {
            var thamSo = HttpUtility.ParseQueryString(request.Url.Query);
            thamSo["trang"] = trang.ToString();

            string url = request.Url.AbsolutePath + "?" + thamSo;

            html.Append("<a href=\"")
                .Append(HttpUtility.HtmlAttributeEncode(url))
                .Append(dangChon ? "\" class=\"active\">" : "\">")
                .Append(HttpUtility.HtmlEncode(chu))
                .Append("</a>");
        }
    }
}
