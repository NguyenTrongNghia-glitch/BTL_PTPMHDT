using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace Presentation.App_Start
{
    // Gọi Gemini bằng REST (generateContent). Khóa chỉ nằm ở máy chủ
    public static class GeminiClient
    {
        public const string ModelMacDinh = "gemini-3.5-flash-lite";
        public const string DiaChiGoc = "https://generativelanguage.googleapis.com/v1beta/models/";

        // lichSu: các cặp [câu hỏi, câu trả lời] trước đó
        public static string Hoi(
            string khoa,
            string model,
            string huongDan,
            IEnumerable<string[]> lichSu,
            string cau,
            string diaChiGoc = DiaChiGoc)
        {
            var noiDung = new List<object>();

            foreach (string[] luot in lichSu)
            {
                noiDung.Add(Luot("user", luot[0]));
                noiDung.Add(Luot("model", luot[1]));
            }
            noiDung.Add(Luot("user", cau));

            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            byte[] than = Encoding.UTF8.GetBytes(serializer.Serialize(new
            {
                system_instruction = new { parts = new[] { new { text = huongDan } } },
                contents = noiDung,
                generationConfig = new { maxOutputTokens = 2048 }
            }));

            var yeuCau = (HttpWebRequest)WebRequest.Create(diaChiGoc + Uri.EscapeDataString(model) + ":generateContent");
            yeuCau.Method = "POST";
            yeuCau.ContentType = "application/json; charset=utf-8";
            yeuCau.Headers.Add("x-goog-api-key", khoa);
            yeuCau.Timeout = 20000;

            using (Stream ghi = yeuCau.GetRequestStream())
                ghi.Write(than, 0, than.Length);

            using (var traVe = (HttpWebResponse)yeuCau.GetResponse())
            using (var doc = new StreamReader(traVe.GetResponseStream(), Encoding.UTF8))
                return DocCauTraLoi(serializer.DeserializeObject(doc.ReadToEnd()));
        }

        private static object Luot(string vai, string chu)
        {
            return new { role = vai, parts = new[] { new { text = chu } } };
        }

        private static string DocCauTraLoi(object json)
        {
            var chu = new StringBuilder();
            var goc = json as IDictionary<string, object>;
            object x;

            if (goc != null && goc.TryGetValue("candidates", out x) && x is IList && ((IList)x).Count > 0)
            {
                var ungVien = ((IList)x)[0] as IDictionary<string, object>;
                var nd = ungVien != null && ungVien.TryGetValue("content", out x) ? x as IDictionary<string, object> : null;

                if (nd != null && nd.TryGetValue("parts", out x) && x is IList)
                {
                    foreach (object p in (IList)x)
                    {
                        var phan = p as IDictionary<string, object>;
                        // Bỏ phần suy nghĩ của model nếu có
                        if (phan == null || (phan.ContainsKey("thought") && true.Equals(phan["thought"])))
                            continue;
                        if (phan.TryGetValue("text", out x))
                            chu.Append(x as string);
                    }
                }
            }

            return chu.ToString().Trim();
        }
    }
}
