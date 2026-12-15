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
    public class CategorieConfiguration : IEntityTypeConfiguration<Categories>
    {
        public void Configure(EntityTypeBuilder<Categories> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).IsRequired(false).HasMaxLength(300);

            builder.HasOne(c => c.ParentCategory)
                   .WithMany(c => c.SubCategories)
                   .HasForeignKey(c => c.ParentCategoryId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);


            #region Data Seeding
            builder.HasData(
                new Categories() { Id = 1, Name = "Programming", Description = "Software Development", ParentCategoryId = null },
                new Categories() { Id = 2, Name = "Backend", Description = "Server-Side", ParentCategoryId = 1 },
                new Categories() { Id = 3, Name = "Frontend", Description = "Client-Side", ParentCategoryId = 1 },
                new Categories() { Id = 4, Name = "ASP.NET Core", Description = ".NET APIs", ParentCategoryId = 2 },
                new Categories() { Id = 5, Name = "Databases", Description = "SQL & EF Core", ParentCategoryId = 2 },
                new Categories() { Id = 6, Name = "React", Description = "UI Library", ParentCategoryId = 3 }
            );
            #endregion
        }

    }
}
