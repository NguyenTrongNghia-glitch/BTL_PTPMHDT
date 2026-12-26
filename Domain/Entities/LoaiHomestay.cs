using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class LoaiHomestay
    {
        public LoaiHomestay()
        {
            Homestays = new HashSet<Homestay>();
        }

        [Key]
        public int MaLoai { get; set; }

        [Required]
        [StringLength(100)]
        public string TenLoai { get; set; }

        [StringLength(500)]
        public string MoTa { get; set; }

        public virtual ICollection<Homestay> Homestays { get; set; }
    }
}