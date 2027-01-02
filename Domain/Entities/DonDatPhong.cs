using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class DonDatPhong
    {
        public DonDatPhong()
        {
            YeuCauHuys = new HashSet<YeuCauHuy>();
        }

        [Key]
        public int MaDonDatPhong { get; set; }

        [Required]
        public int MaNguoiDung { get; set; }

        [Required]
        public int MaHomestay { get; set; }

        public DateTime NgayNhanPhong { get; set; }

        public DateTime NgayTraPhong { get; set; }

        public int SoLuongKhach { get; set; }

        [Column(TypeName = "money")]
        public decimal TongTien { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; }

        public DateTime NgayDat { get; set; }

        [StringLength(1000)]
        public string GhiChu { get; set; }

        // Mã giảm giá đã dùng. TongTien là số tiền SAU khi giảm
        public int? MaGiam { get; set; }

        public decimal SoTienGiam { get; set; }

        [ForeignKey("MaGiam")]
        public virtual MaGiamGia MaGiamGia { get; set; }

        [ForeignKey("MaNguoiDung")]
        public virtual NguoiDung NguoiDung { get; set; }

        [ForeignKey("MaHomestay")]
        public virtual Homestay Homestay { get; set; }

        public virtual ThanhToan ThanhToan { get; set; }

        public virtual ICollection<YeuCauHuy> YeuCauHuys { get; set; }
    }
}