using System;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using Application.Constants;
using Application.DTOs.Admin;
using Application.Interfaces.Services;
using Application.Services;
using Presentation.App_Start;
using Presentation.Security;

namespace Presentation.Admin
{
    // Chỉ tài khoản có VaiTro = "Admin" mới vào được
    public partial class DonDatPhong : AdminRequiredPage
    {
        private static readonly string[] CacTab = { "all", "pending", "cancel_req", "confirmed", "completed", "closed" };

        private Infrastructure.Data.DbContext _context;
        private Infrastructure.Data.DbContext _contextHuy;
        private IQuanTriDonService _service;
        private IQuanTriYeuCauHuyService _serviceHuy;

        protected string Json = "[]";
        protected string ThongBao = "";

        private IQuanTriDonService Service
        {
            get { return _service ?? (_service = HomestayServiceFactory.CreateQuanTriDonService(out _context)); }
        }

        private IQuanTriYeuCauHuyService ServiceHuy
        {
            get { return _serviceHuy ?? (_serviceHuy = HomestayServiceFactory.CreateQuanTriYeuCauHuyService(out _contextHuy)); }
        }

        protected override void OnInit(EventArgs e)
        {
            // Chống giả mạo yêu cầu từ trang web khác
            ViewStateUserKey = Session.SessionID;
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            hfMa.Value = Request.QueryString["ma"] ?? "";
            // Có ?ma= (từ trang Tổng quan, Tài khoản) thì mở sẵn chi tiết
            hfMo.Value = hfMa.Value.Length > 0 ? "1" : "";
            hfTab.Value = Request.QueryString["tab"] ?? "all";
            hfTim.Value = Request.QueryString["tim"] ?? "";
            hfTu.Value = Request.QueryString["tu"] ?? "";
            hfDen.Value = Request.QueryString["den"] ?? "";
            hfTrang.Value = Request.QueryString["trang"] ?? "1";
        }

        protected override void OnPreRender(EventArgs e)
        {
            var yeuCau = ServiceHuy.LayDanhSachChoDuyet()
                .GroupBy(x => x.MaDonDatPhong)
                .ToDictionary(g => g.Key, g => g.First().LyDoHuy);

            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            Json = serializer.Serialize(Service.LayDanhSach(null, "", null, null)
                .Select(d => ChuyenSangJson(d, yeuCau.ContainsKey(d.MaDonDatPhong) ? yeuCau[d.MaDonDatPhong] : null))
                .ToList());

            ThongBao = Session["ThongBaoDon"] as string ?? "";
            Session.Remove("ThongBaoDon");
            base.OnPreRender(e);
        }

        protected override void OnUnload(EventArgs e)
        {
            if (_context != null) _context.Dispose();
            if (_contextHuy != null) _contextHuy.Dispose();
            base.OnUnload(e);
        }

        // Quy tắc hiện nút nằm ở đây; service vẫn kiểm tra lại khi bấm
        private static object ChuyenSangJson(DonAdminDto d, string lyDoHuy)
        {
            bool choXacNhan = d.TrangThai == MaTrangThai.DonChoXacNhan;
            bool daXacNhan = d.TrangThai == MaTrangThai.DonDaXacNhan;
            bool daHoanThanh = d.TrangThai == MaTrangThai.DonDaHoanThanh;
            bool coYeuCau = d.CoYeuCauHuyChoDuyet;
            bool coCocQr = d.PhuongThuc == MaTrangThai.PhuongThucQr;
            bool denNgayNhan = DateTime.Today >= d.NgayNhanPhong.Date;
            bool denNgayTra = DateTime.Today >= d.NgayTraPhong.Date;

            string nhom = coYeuCau && (choXacNhan || daXacNhan) ? "cancel_req"
                : choXacNhan ? "pending"
                : daXacNhan ? "confirmed"
                : daHoanThanh ? "completed"
                : "closed";

            string huongDan = "";
            if (coYeuCau && d.DaThanhToan)
                huongDan = "Khách đã trả đủ tiền nên không thể duyệt hủy.";
            else if (choXacNhan && !coCocQr && !coYeuCau)
                huongDan = "Khách chưa gửi yêu cầu cọc QR nên chưa xác nhận được.";
            else if (daXacNhan && !d.DaThanhToan && !denNgayNhan)
                huongDan = "Nút check-in sẽ hiện từ ngày " + Ngay(d.NgayNhanPhong) + ".";
            else if (daXacNhan && d.DaThanhToan && !denNgayTra)
                huongDan = "Đã thu đủ tiền. Nút hoàn thành sẽ hiện từ ngày " + Ngay(d.NgayTraPhong) + ".";
            else if (!choXacNhan && !daXacNhan && !(daHoanThanh && !d.DaThanhToan))
                huongDan = "Đơn đã đóng, không còn thao tác.";

            return new
            {
                Ma = d.MaDonDatPhong,
                Khach = d.TenKhach,
                d.Email,
                Sdt = d.SoDienThoai,
                Homestay = d.TenHomestay,
                NgayDat = Ngay(d.NgayDat),
                NgayDatIso = d.NgayDat.ToString("yyyy-MM-dd"),
                Nhan = Ngay(d.NgayNhanPhong),
                Tra = Ngay(d.NgayTraPhong),
                SoDem = (d.NgayTraPhong.Date - d.NgayNhanPhong.Date).Days,
                SoKhach = d.SoLuongKhach,
                d.TongTien,
                d.TienCoc,
                d.PhuongThuc,
                ThanhToan = d.TrangThaiThanhToan,
                d.TrangThai,
                d.GhiChu,
                Nhom = nhom,
                LyDoHuy = lyDoHuy,
                HuongDan = huongDan,
                XacNhan = choXacNhan && coCocQr && !coYeuCau,
                TuChoi = choXacNhan && !coYeuCau,
                Huy = choXacNhan && !coYeuCau,
                DuyetHuy = nhom == "cancel_req" && !d.DaThanhToan,
                TuChoiHuy = nhom == "cancel_req",
                CheckIn = !coYeuCau && (daXacNhan || daHoanThanh) && !d.DaThanhToan && denNgayNhan,
                KhongDen = !coYeuCau && daXacNhan && !d.DaThanhToan && denNgayNhan,
                HoanThanh = !coYeuCau && daXacNhan && d.DaThanhToan && denNgayTra
            };
        }

        private static string Ngay(DateTime ngay)
        {
            return ngay.ToString("dd'/'MM'/'yyyy");
        }

        protected void btnThucHien_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(hfMa.Value, out ma)) return;

            Session["ThongBaoDon"] = ThucHien(hfViec.Value, ma);

            // Chuyển hướng để F5 không gửi lại thao tác, giữ nguyên bộ lọc
            string tab = CacTab.Contains(hfTab.Value) ? hfTab.Value : "all";
            int trang;
            if (!int.TryParse(hfTrang.Value, out trang)) trang = 1;

            Response.Redirect(ResolveUrl("~/Admin/DonDatPhong.aspx")
                + "?tab=" + tab
                + "&tim=" + HttpUtility.UrlEncode(hfTim.Value)
                + "&tu=" + HttpUtility.UrlEncode(hfTu.Value)
                + "&den=" + HttpUtility.UrlEncode(hfDen.Value)
                + "&trang=" + trang
                + (hfMo.Value == "1" ? "&ma=" + ma : ""));
        }

        private string ThucHien(string viec, int ma)
        {
            switch (viec)
            {
                case "XacNhan": return Service.XacNhan(ma);
                case "TuChoi": return Service.TuChoi(ma);
                case "Huy": return Service.HuyDon(ma);
                case "CheckIn": return Service.GhiNhanDaThanhToan(ma);
                case "KhongDen": return Service.KhachKhongDen(ma);
                case "HoanThanh": return Service.DanhDauHoanThanh(ma);
                case "DuyetHuy":
                case "TuChoiHuy":
                    var yeuCau = ServiceHuy.LayDanhSachChoDuyet()
                        .FirstOrDefault(x => x.MaDonDatPhong == ma);
                    if (yeuCau == null) return "Đơn không còn yêu cầu hủy chờ duyệt.";
                    return viec == "DuyetHuy"
                        ? ServiceHuy.Duyet(yeuCau.MaYeuCauHuy)
                        : ServiceHuy.TuChoi(yeuCau.MaYeuCauHuy);
                default:
                    return "Thao tác không hợp lệ.";
            }
        }
    }
}
