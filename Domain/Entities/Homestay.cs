using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Homestay
    {
        public Homestay()
        {
            HinhAnhs = new HashSet<HinhAnh>();
            HomestayTienNghis = new HashSet<Homestay_TienNghi>();
            DonDatPhongs = new HashSet<DonDatPhong>();
            DanhGias = new HashSet<DanhGia>();
        }

        [Key]
        public int MaHomestay { get; set; }

        [Required]
        public int MaLoai { get; set; }

        [Required]
        [StringLength(150)]
        public string TenHomestay { get; set; }

        [Required]
        [StringLength(255)]
        public string DiaChi { get; set; }

        [StringLength(100)]
        public string KhuVuc { get; set; }

        [StringLength(2000)]
        public string MoTa { get; set; }

        [Column(TypeName = "money")]
        public decimal GiaMoiDem { get; set; }

        public int SoLuongKhach { get; set; }

        public int SoPhongNgu { get; set; }

        public int SoPhongTam { get; set; }

        public bool TrangThai { get; set; }

        [ForeignKey("MaLoai")]
        public virtual LoaiHomestay LoaiHomestay { get; set; }

        public virtual ICollection<HinhAnh> HinhAnhs { get; set; }

        public virtual ICollection<Homestay_TienNghi> HomestayTienNghis { get; set; }

        public virtual ICollection<DonDatPhong> DonDatPhongs { get; set; }

        public virtual ICollection<DanhGia> DanhGias { get; set; }
    }
}