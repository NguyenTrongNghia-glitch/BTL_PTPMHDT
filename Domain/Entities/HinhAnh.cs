using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class HinhAnh
    {
        [Key]
        public int MaHinhAnh { get; set; }

        [Required]
        public int MaHomestay { get; set; }

        [Required]
        [StringLength(255)]
        public string DuongDanAnh { get; set; }

        public bool AnhDaiDien { get; set; }

        [ForeignKey("MaHomestay")]
        public virtual Homestay Homestay { get; set; }
    }
}