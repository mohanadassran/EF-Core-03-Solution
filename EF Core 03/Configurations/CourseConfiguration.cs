using EF_Core_03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_03.Configurations
{
    internal class CourseConfiguration : IEntityTypeConfiguration<Courses>
    {
        public void Configure(EntityTypeBuilder<Courses> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Description).IsRequired(false).HasMaxLength(1000);
            builder.Property(c => c.Price).IsRequired().HasPrecision(10, 2);
            builder.Property(c => c.Level).IsRequired();
            builder.Property(c => c.IsPublished).IsRequired();
            builder.Property(c => c.PublishedDate).IsRequired(false); 

            builder.HasOne(c => c.Instructor)
                   .WithMany(i => i.Courses)
                   .HasForeignKey(c => c.InstructorId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Category)
                   .WithMany(cat => cat.Courses)
                   .HasForeignKey(c => c.CategoryId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            #region Data Seeding
            builder.HasData(
                new Courses() { Id = 1, Title = "EF Core Mastery", Description = "Deep dive into EF Core", Price = 500m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedDate = new DateTime(2025, 2, 1), InstructorId = 1, CategoryId = 5 },
                new Courses() { Id = 2, Title = "ASP.NET Core Web API", Description = "REST APIs", Price = 750m, Level = CourseLevel.Advanced, IsPublished = true, PublishedDate = new DateTime(2025, 3, 1), InstructorId = 1, CategoryId = 4 },
                new Courses() { Id = 3, Title = "C# Basics", Description = "Start from zero", Price = 250m, Level = CourseLevel.Beginner, IsPublished = true, PublishedDate = new DateTime(2025, 4, 1), InstructorId = 2, CategoryId = 1 },
                new Courses() { Id = 4, Title = "SQL Server Tuning", Description = "Indexing & queries", Price = 600m, Level = CourseLevel.Advanced, IsPublished = true, PublishedDate = new DateTime(2025, 5, 1), InstructorId = 2, CategoryId = 5 },
                new Courses() { Id = 5, Title = "React for Beginners", Description = null, Price = 300m, Level = CourseLevel.Beginner, IsPublished = false, PublishedDate = null, InstructorId = 3, CategoryId = 6 },
                new Courses() { Id = 6, Title = "Clean Architecture", Description = "Enterprise patterns", Price = 900m, Level = CourseLevel.Intermediate, IsPublished = false, PublishedDate = null, InstructorId = 3, CategoryId = 4 }
            );
            #endregion
        }
    }
}
