

using Microsoft.EntityFrameworkCore;
using StudentSystem.Models;

namespace StudentSystem.Data
    {
        public class StudentSystemContext : DbContext
        {
            public DbSet<Student> Students { get; set; }
            public DbSet<Course> Courses { get; set; }
            public DbSet<Resource> Resources { get; set; }
            public DbSet<Homework> Homeworks { get; set; }
            public DbSet<StudentCourse> StudentCourses { get; set; }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=StudentSystemDb;Trusted_Connection=True;");
            }

            


            }
        }

    


