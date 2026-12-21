using Microsoft.EntityFrameworkCore;

namespace EFcrudMVC.Models
{
    public class KDataContext : DbContext
    {
        public DbSet<Emp> Emps { get; set; }

        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<Subject> Subjects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EFDB;Integrated Security=True");
        }
    }
}
