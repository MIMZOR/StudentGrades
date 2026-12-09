using Microsoft.EntityFrameworkCore;
using StudentGrades.Models;

namespace StudentGrades.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<SubjectGrade> Subjects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=StudentGradesDb;Trusted_Connection=True;");
            }
        }
    }
}

