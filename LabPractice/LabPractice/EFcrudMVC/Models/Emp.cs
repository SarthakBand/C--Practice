using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EFcrudMVC.Models
{
    [Table("Emp")]
    public class Emp
    {
        [Key]
        [Column("No")]
        public int No { get; set; }

        [Column("Name")]
        [StringLength(50)]
        public string Name { get; set; }

        [Column("Address")]
        [StringLength(50)]
        public string Address { get; set; }
    }
}
