using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class MaGiamGia
    {
        [Key]
        public int MaGiam { get; set; }

        [Required]
        [StringLength(30)]
        public string MaCode { get; set; }

        // "PhanTram" hoặc "SoTien"
        [Required]
        [StringLength(10)]
        public string Loai { get; set; }

        public decimal MucGiam { get; set; }

        // Chỉ dùng cho mã phần trăm, để trống là không giới hạn
        public decimal? GiamToiDa { get; set; }

        public decimal DonToiThieu { get; set; }

        [Column(TypeName = "date")]
        public DateTime NgayBatDau { get; set; }

        [Column(TypeName = "date")]
        public DateTime NgayKetThuc { get; set; }

        // Tổng số lượt phát hành. Lượt còn lại = SoLuot - số đơn đang giữ mã
        public int SoLuot { get; set; }

        public bool TrangThai { get; set; }
    }
}
