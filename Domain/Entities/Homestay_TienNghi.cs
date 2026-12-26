using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Homestay_TienNghi
    {
        [Key, Column(Order = 0)]
        public int MaHomestay { get; set; }

        [Key, Column(Order = 1)]
        public int MaTienNghi { get; set; }

        [ForeignKey("MaHomestay")]
        public virtual Homestay Homestay { get; set; }

        [ForeignKey("MaTienNghi")]
        public virtual TienNghi TienNghi { get; set; }
    }
}