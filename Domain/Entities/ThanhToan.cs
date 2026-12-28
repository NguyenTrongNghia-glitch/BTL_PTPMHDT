using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class ThanhToan
    {
        [Key]
        [ForeignKey("DonDatPhong")]
        public int MaDonDatPhong { get; set; }

        [Required]
        [StringLength(50)]
        public string PhuongThuc { get; set; }

        [Column(TypeName = "money")]
        public decimal SoTien { get; set; }

        public DateTime? NgayThanhToan { get; set; }

        // Tiền cọc (30%) và ngày Admin nhận cọc
        [Column(TypeName = "money")]
        public decimal? TienCoc { get; set; }

        public DateTime? NgayCoc { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; }

        [StringLength(100)]
        public string MaGiaoDich { get; set; }

        public virtual DonDatPhong DonDatPhong { get; set; }
    }
}