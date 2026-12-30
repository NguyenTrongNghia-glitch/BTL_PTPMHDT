
namespace Application.DTOs.Homestays
{
    public class HomestayListDto
    {
        public int MaHomestay { get; set; }

        public string TenHomestay { get; set; }

        public string TenLoai { get; set; }

        public string DiaChi { get; set; }

        public string KhuVuc { get; set; }

        public string MoTa { get; set; }

        public decimal GiaMoiDem { get; set; }

        public int SoLuongKhach { get; set; }

        public int SoPhongNgu { get; set; }

        public int SoPhongTam { get; set; }

        public string AnhDaiDien { get; set; }

        public bool TrangThai { get; set; }

        public System.Collections.Generic.List<string> TienNghis { get; set; }
    }
}
