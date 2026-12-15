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
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructors>
    {
        public void Configure(EntityTypeBuilder<Instructors> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.FullName).IsRequired().HasMaxLength(150);
            builder.Property(i => i.Email).IsRequired().HasMaxLength(200);
            builder.Property(i => i.Bio).IsRequired(false).HasMaxLength(500);
            builder.Property(i => i.JoinedDate).IsRequired();

            #region Data Seeding
            builder.HasData(
                new Instructors() { Id = 1, FullName = "Ahmed Ali", Email = "ahmed@platform.com", Bio = "Senior .NET Architect", JoinedDate = new DateTime(2025, 1, 10) },
                new Instructors() { Id = 2, FullName = "Sara Hassan", Email = "sara@platform.com", Bio = "Database Specialist", JoinedDate = new DateTime(2025, 3, 15) },
                new Instructors() { Id = 3, FullName = "Omar Khaled", Email = "omar@platform.com", Bio = null, JoinedDate = new DateTime(2025, 6, 1) }
            );
            #endregion
        }
    }
}
