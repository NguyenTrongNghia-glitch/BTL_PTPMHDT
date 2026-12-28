using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class HinhAnhDuLieu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaHinhAnh { get; set; }

        [Required]
        public byte[] DuLieu { get; set; }

        [Required]
        [StringLength(50)]
        public string LoaiNoiDung { get; set; }
    }
}