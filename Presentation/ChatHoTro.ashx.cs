using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using Application.Services;
using Infrastructure.Repositories;
using Presentation.App_Start;

namespace Presentation
{
    public class ChatHoTro : IHttpHandler, IRequiresSessionState
    {
        private const int SoCauMoiNgay = 10;   // mỗi khách
        private const int DoDaiToiDa = 300;
        private const int SoLuotNho = 3;       // số lượt hỏi đáp trước đó gửi kèm

        private static readonly object Khoa = new object();
        private static readonly Dictionary<int, int> DaHoi = new Dictionary<int, int>();
        private static DateTime _ngayDem = DateTime.Today;

        public bool IsReusable { get { return true; } }

        public void ProcessRequest(HttpContext context)
        {
            // Trang web khác không tự gắn được header này
            if (context.Request.HttpMethod != "POST" || context.Request.Headers["X-Requested-With"] != "chat")
            {
                context.Response.StatusCode = 400;
                return;
            }

            if (context.Session["MaNguoiDung"] == null)
            {
                Gui(context, "Vui lòng đăng nhập để chat.");
                return;
            }

            // Nội dung chỉ hiển thị bằng textContent nên cho phép ký tự < >
            string cau = (context.Request.Unvalidated.Form["cau"] ?? "").Trim();

            if (cau.Length == 0 || cau.Length > DoDaiToiDa)
            {
                Gui(context, "Câu hỏi phải có từ 1 đến " + DoDaiToiDa + " ký tự.");
                return;
            }

            string[] caiDat = DocCaiDat(context);
            if (caiDat.Length == 0)
            {
                Gui(context, "Trợ lý chưa được cấu hình. Bạn vui lòng liên hệ Admin.");
                return;
            }

            if (!ConLuot(Convert.ToInt32(context.Session["MaNguoiDung"])))
            {
                Gui(context, "Bạn đã dùng hết " + SoCauMoiNgay + " câu hỏi hôm nay. Vui lòng liên hệ Admin.");
                return;
            }

            cau = ChatHoTroService.CheThongTin(cau);

            // Khóa lịch sử theo người dùng để đổi tài khoản không thấy câu của người trước
            string tenLichSu = "ChatLichSu_" + context.Session["MaNguoiDung"];
            var lichSu = context.Session[tenLichSu] as List<string[]> ?? new List<string[]>();

            try
            {
                string huongDan;
                using (var db = new Infrastructure.Data.DbContext())
                {
                    huongDan = new ChatHoTroService(new LichPhongRepository(db), new MaGiamGiaRepository(db))
                        .SoanHuongDan(DateTime.Today);
                }

                string traLoi = GeminiClient.Hoi(
                    caiDat[0],
                    caiDat.Length > 1 ? caiDat[1] : GeminiClient.ModelMacDinh,
                    huongDan, lichSu, cau);

                if (traLoi.Length == 0)
                {
                    Gui(context, "Mình chưa trả lời được câu này. Bạn hỏi lại cách khác hoặc liên hệ Admin nhé.");
                    return;
                }

                lichSu.Add(new[] { cau, traLoi });
                context.Session[tenLichSu] = lichSu.Skip(Math.Max(0, lichSu.Count - SoLuotNho)).ToList();
                Gui(context, traLoi);
            }
            catch (WebException ex)
            {
                var res = ex.Response as HttpWebResponse;
                System.Diagnostics.Trace.TraceError("Gemini: " + ex.Message);
                Gui(context, res != null && (int)res.StatusCode == 429
                    ? "Trợ lý đang hết lượt trả lời. Bạn thử lại sau hoặc liên hệ Admin."
                    : "Không kết nối được trợ lý. Bạn thử lại sau hoặc liên hệ Admin.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Chat: " + ex);
                Gui(context, "Trợ lý đang gặp lỗi. Bạn vui lòng liên hệ Admin.");
            }
        }

        // App_Data/gemini.txt: dòng 1 là API key, dòng 2 (nếu có) là tên model. IIS không cho tải thư mục này
        private static string[] DocCaiDat(HttpContext context)
        {
            string duongDan = context.Server.MapPath("~/App_Data/gemini.txt");

            return File.Exists(duongDan)
                ? File.ReadAllLines(duongDan).Select(x => x.Trim()).Where(x => x.Length > 0).ToArray()
                : new string[0];
        }

        // Đếm trong bộ nhớ: khởi động lại web thì đếm lại từ đầu
        private static bool ConLuot(int maNguoiDung)
        {
            lock (Khoa)
            {
                if (_ngayDem != DateTime.Today)
                {
                    DaHoi.Clear();
                    _ngayDem = DateTime.Today;
                }

                int so;
                DaHoi.TryGetValue(maNguoiDung, out so);
                if (so >= SoCauMoiNgay)
                    return false;

                DaHoi[maNguoiDung] = so + 1;
                return true;
            }
        }

        private static void Gui(HttpContext context, string traLoi)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Write(new JavaScriptSerializer().Serialize(new { traLoi }));
        }
    }
}
