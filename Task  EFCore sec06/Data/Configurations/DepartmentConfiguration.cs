using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task__EFCore_sec06.Data.Models;

namespace Task__EFCore_sec06.Data.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.DepartmentId);

            builder.Property(d => d.Name).IsRequired().HasMaxLength(200);
            builder.HasIndex(d => d.Name).IsUnique();

            builder.Property(d => d.OfficeLocation).HasMaxLength(100);

            builder.HasOne(d => d.HeadOfDepartment)
            .WithOne(i => i.HeadedDepartment)
            .HasForeignKey<Department>(d => d.HeadOfDepartmentId)
            .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
