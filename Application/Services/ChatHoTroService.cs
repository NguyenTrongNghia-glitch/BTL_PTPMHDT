using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Services
{
    // Soạn dữ liệu cho trợ lý chat. Không đưa thông tin khách hàng nào vào đây.
    public class ChatHoTroService
    {
        public const int SoNgayXemTruoc = 60;

        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        private readonly ILichPhongRepository _lich;
        private readonly IMaGiamGiaRepository _ma;

        public ChatHoTroService(ILichPhongRepository lich, IMaGiamGiaRepository ma)
        {
            _lich = lich;
            _ma = ma;
        }

        public string SoanHuongDan(DateTime homNay)
        {
            homNay = homNay.Date;
            DateTime het = homNay.AddDays(SoNgayXemTruoc);

            List<DonDatPhong> don = _lich.LayDon(homNay, het);
            List<KhoaPhong> khoa = _lich.LayKhoa(homNay, het);

            var s = new StringBuilder();
            s.AppendLine("Bạn là trợ lý hỗ trợ khách của website đặt phòng Homestay Booking.");
            s.AppendLine("Quy tắc:");
            s.AppendLine("- Chỉ trả lời về phòng trống, giá phòng, thông tin homestay, mã giảm giá và cách áp mã.");
            s.AppendLine("- Chỉ dùng DỮ LIỆU bên dưới. Không có thông tin thì nói chưa rõ và mời liên hệ Admin, không đoán.");
            s.AppendLine("- Bạn không đặt, hủy, sửa đơn hay giữ phòng được. Không tự tạo mã hoặc hứa giảm giá.");
            s.AppendLine("- Trả lời ngắn bằng tiếng Việt, văn bản thường (không Markdown). Gợi ý tối đa 5 phòng.");
            s.AppendLine("- Khách hỏi phòng trống mà chưa nói ngày thì hỏi lại ngày nhận, ngày trả, số khách.");
            s.AppendLine("- Nhận phòng ngày A, trả ngày B nghĩa là ở các đêm từ A đến trước B. Phòng trống khi không đêm nào trong đó bị bận.");
            s.AppendLine("- Tiền phòng = số đêm x giá mỗi đêm.");
            s.AppendLine("Cách đặt và áp mã: vào trang Khám phá, chọn homestay, bấm đặt phòng, chọn ngày và số khách, "
                + "nhập mã vào ô 'Nhập mã giảm giá', bấm 'Áp dụng', rồi xác nhận đặt phòng. Mỗi khách dùng mỗi mã một lần.");
            s.AppendLine();
            s.AppendLine("DỮ LIỆU");
            s.AppendLine("Hôm nay: " + Ngay(homNay) + ". Lịch bận chỉ có đến trước ngày " + Ngay(het)
                + "; ngày xa hơn thì bảo khách xem trên trang đặt phòng.");
            s.AppendLine("Homestay (tên | loại | khu vực | giá mỗi đêm | tối đa khách | phòng ngủ | các đêm đã bận):");

            foreach (Homestay h in _lich.LayHomestay().Where(x => x.TrangThai).OrderBy(x => x.TenHomestay))
            {
                var ban = don.Where(x => x.MaHomestay == h.MaHomestay)
                    .Select(x => Tuple.Create(x.NgayNhanPhong.Date, x.NgayTraPhong.Date))
                    .Concat(khoa.Where(x => x.MaHomestay == h.MaHomestay)
                        .Select(x => Tuple.Create(x.TuNgay.Date, x.DenNgay.Date)))
                    .OrderBy(x => x.Item1)
                    .Select(x => Dem(x.Item1 < homNay ? homNay : x.Item1, x.Item2));

                string lichBan = string.Join(", ", ban);

                s.AppendLine("- " + h.TenHomestay
                    + " | " + (h.LoaiHomestay == null ? "" : h.LoaiHomestay.TenLoai)
                    + " | " + h.KhuVuc
                    + " | " + Tien(h.GiaMoiDem)
                    + " | " + h.SoLuongKhach
                    + " | " + h.SoPhongNgu
                    + " | " + (lichBan.Length == 0 ? "không" : lichBan));
            }

            s.AppendLine("Mã giảm giá đang dùng được:");
            int soMa = 0;

            foreach (MaGiamGia m in _ma.LayTatCa())
            {
                if (!m.TrangThai || m.NgayKetThuc.Date < homNay)
                    continue;

                int conLai = m.SoLuot - _ma.LayDonDungMa(m.MaGiam).Count(QuyTacMaGiam.DangGiuLuot);
                if (conLai <= 0)
                    continue;

                string muc = m.Loai == QuyTacMaGiam.PhanTram
                    ? "giảm " + m.MucGiam.ToString("0.##", Vi) + "%"
                        + (m.GiamToiDa.HasValue ? ", tối đa " + Tien(m.GiamToiDa.Value) : "")
                    : "giảm " + Tien(m.MucGiam);

                s.AppendLine("- " + m.MaCode + ": " + muc + "; đơn từ " + Tien(m.DonToiThieu)
                    + "; dùng từ " + Ngay(m.NgayBatDau) + " đến " + Ngay(m.NgayKetThuc));
                soMa++;
            }

            if (soMa == 0)
                s.AppendLine("- Hiện không có mã nào.");

            return s.ToString();
        }

        // Che email và số điện thoại trước khi gửi ra ngoài
        public static string CheThongTin(string cau)
        {
            cau = Regex.Replace(cau ?? "", @"[\w.+-]+@[\w-]+(\.[\w-]+)+", "[email]");
            return Regex.Replace(cau, @"(?<!\d)(\+84|0)(?:[ .-]?\d){9}(?!\d)", "[số điện thoại]");
        }

        private static string Dem(DateTime nhan, DateTime tra)
        {
            DateTime cuoi = tra.AddDays(-1);
            return cuoi <= nhan ? Ngay(nhan) : "từ " + Ngay(nhan) + " đến hết " + Ngay(cuoi);
        }

        private static string Ngay(DateTime d)
        {
            return d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        private static string Tien(decimal so)
        {
            return so.ToString("N0", Vi) + " đ";
        }
    }
}
