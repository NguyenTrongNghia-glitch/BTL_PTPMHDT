using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class NguoiDung
    {
        public NguoiDung()
        {
            DonDatPhongs = new HashSet<DonDatPhong>();
            DanhGias = new HashSet<DanhGia>();
        }

        [Key]
        public int MaNguoiDung { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(50)]
        public string TenDangNhap { get; set; }

        [Required]
        [StringLength(255)]
        public string MatKhau { get; set; }

        [StringLength(15)]
        public string SoDienThoai { get; set; }

        [StringLength(255)]
        public string DiaChi { get; set; }

        [Required]
        [StringLength(20)]
        public string VaiTro { get; set; }

        public bool TrangThai { get; set; }

        public DateTime NgayTao { get; set; }

        public virtual ICollection<DonDatPhong> DonDatPhongs { get; set; }

        public virtual ICollection<DanhGia> DanhGias { get; set; }
    }
}