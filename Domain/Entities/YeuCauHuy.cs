using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class YeuCauHuy
    {
        [Key]
        public int MaYeuCauHuy { get; set; }

        [Required]
        public int MaDonDatPhong { get; set; }

        [Required]
        [StringLength(1000)]
        public string LyDoHuy { get; set; }

        public DateTime NgayYeuCau { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; }

        public DateTime? NgayXuLy { get; set; }

        [ForeignKey("MaDonDatPhong")]
        public virtual DonDatPhong DonDatPhong { get; set; }
    }
}