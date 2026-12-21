using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFcrudMVC.Models
{
    [Table("Subject")]
    public class Subject
    {
        [Key]
        [Column("SubjectId")]
        public int SubjectId { get; set; }

        [Column("SubjectTitle")]
        [StringLength(50)]
        public string SubjectTitle { get; set; }

        public List<Trainer> Trainers { get; set; }
    }
}
