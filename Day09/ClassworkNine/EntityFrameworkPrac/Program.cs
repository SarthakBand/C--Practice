using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameworkPrac
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LABDataContext context = new LABDataContext();

            //-------------------- EMP TABLE --------------------

            // Adding records in Emp table 
            context.Emps.Add(new Emp()
            {
                Name = "Prajwal",
                Address = "Rahuri"
            });

            context.Emps.Add(new Emp()
            {
                Name = "Farhan",
                Address = "Solapur"
            });

            context.SaveChanges();


            // Viewing records from Emp table
            Console.WriteLine("\n------ EMP TABLE ------");

            foreach (var emp in context.Emps.ToList())
            {
                Console.WriteLine(emp.No + " | " + emp.Name + " | " + emp.Address);
            }


            //-------------------- TRAINER TABLE --------------------

            // Adding records in Trainer table
            context.Trainers.Add(new Trainer()
            {
                TrainerName = "Shreyas"
            });

            context.Trainers.Add(new Trainer()
            {
                TrainerName = "Rohit"
            });

            context.SaveChanges();


            // Viewing records from Trainer table
            Console.WriteLine("\n------ TRAINER TABLE ------");

            foreach (var trainer in context.Trainers.ToList())
            {
                Console.WriteLine(trainer.TrainerId + " | " + trainer.TrainerName);
            }


            //-------------------- SUBJECT TABLE --------------------

            // Adding records in Subject table

            context.Subjects.Add(new Subject()
            {
                SubjectTitle = "C#"
            });

            context.Subjects.Add(new Subject()
            {
                SubjectTitle = "ADO.NET"
            });

            context.Subjects.Add(new Subject()
            {
                SubjectTitle = "Entity Framework"
            });

            context.SaveChanges();

            // Viewing records from Subject table
            Console.WriteLine("\n------ SUBJECT TABLE ------");

            foreach (var subject in context.Subjects.ToList())
            {
                Console.WriteLine(subject.SubjectId + " | " + subject.SubjectTitle);
            }


            //-------------------- TRAINER WITH SUBJECTS --------------------
            Console.WriteLine("\n------ TRAINER WITH SUBJECTS ------");

            foreach(var trainer in context.Trainers.Include("Subjects"))
            {
                Console.WriteLine(trainer.TrainerName);

                foreach(var subject in trainer.Subjects)
                {
                    Console.WriteLine(" -- " + subject.SubjectTitle);
                }
            }
            Console.ReadLine();
        }
    }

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

    [Table("Trainer")]
    public class Trainer
    {
        [Key]
        [Column("TrainerId")]
        public int TrainerId { get; set; }

        [Column("TrainerName")]
        [StringLength(50)]
        public string TrainerName { get; set; }

        public List<Subject> Subjects { get; set; }
    }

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


    public class LABDataContext : DbContext
    {
        public DbSet<Emp> Emps { get; set; }

        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<Subject> Subjects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=LAB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
    }
}
