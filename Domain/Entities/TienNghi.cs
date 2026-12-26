using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class TienNghi
    {
        public TienNghi()
        {
            HomestayTienNghis = new HashSet<Homestay_TienNghi>();
        }

        [Key]
        public int MaTienNghi { get; set; }

        [Required]
        [StringLength(100)]
        public string TenTienNghi { get; set; }

        [StringLength(100)]
        public string BieuTuong { get; set; }

        public virtual ICollection<Homestay_TienNghi> HomestayTienNghis { get; set; }
    }
}