using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    // Khoảng ngày Admin khóa phòng: [TuNgay, DenNgay)
    public class KhoaPhong
    {
        [Key]
        public int MaKhoa { get; set; }

        public int MaHomestay { get; set; }

        public DateTime TuNgay { get; set; }

        public DateTime DenNgay { get; set; }

        [Required, StringLength(255)]
        public string LyDo { get; set; }

        public DateTime NgayTao { get; set; }
    }
}
