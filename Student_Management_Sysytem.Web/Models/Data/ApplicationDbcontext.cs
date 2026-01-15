using Microsoft.EntityFrameworkCore;

namespace Student_Management_Sysytem.Web.Models.Data
{
    public class ApplicationDbcontext:DbContext
    {
        public ApplicationDbcontext(DbContextOptions<ApplicationDbcontext> options) : base(options)
        {

        }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, Name = "Rahul", Course = "Dot Net", Age = 25 },
                new Student { StudentId = 2, Name = "Govind", Course = "AWS", Age = 24 },
                new Student { StudentId = 3, Name = "Aditya", Course = "Java", Age = 23 }

                );
        }
    }
}
