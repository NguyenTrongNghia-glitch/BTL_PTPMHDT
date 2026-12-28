using System.Web;

namespace Presentation
{
    public class Anh : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            int id;
            if (!int.TryParse(context.Request.QueryString["id"], out id))
            {
                context.Response.StatusCode = 404;
                return;
            }

            using (var db = new Infrastructure.Data.DbContext())
            {
                var anh = db.HinhAnhDuLieus.Find(id);
                if (anh == null)
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                context.Response.ContentType = anh.LoaiNoiDung;
                context.Response.BinaryWrite(anh.DuLieu);
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
