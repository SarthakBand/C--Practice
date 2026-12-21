using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFcrudMVC.Models
{
    [Table("Trainer")]
    public class Trainer
    {
        [Column("TrainerId")]
        [Key]
        public int TrainerId { get; set; }

        [Column("TrainerName")]
        [StringLength(50)]
        public string TrainerName { get; set; }

        public List<Subject> Subjects { get; set; }
    }
}
