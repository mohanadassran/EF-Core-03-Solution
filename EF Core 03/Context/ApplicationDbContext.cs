using EF_Core_03.Configurations;
using EF_Core_03.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_03.Context
{
    public class ApplicationDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=OnlineLearningPlatform;Trusted_Connection=true;TrustServerCertificate=true;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Categories>(new CategorieConfiguration());
            modelBuilder.ApplyConfiguration<Students>(new StudentConfiguration());
            modelBuilder.ApplyConfiguration<Courses>(new CourseConfiguration());
            modelBuilder.ApplyConfiguration<Instructors>(new InstructorConfiguration());
            modelBuilder.ApplyConfiguration<Enrollments>(new EnrollmentConfiguration());
        }

        public DbSet<Categories> Categories { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Instructors> Instructors { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<Enrollments> Enrollments { get; set; }
    }
}
