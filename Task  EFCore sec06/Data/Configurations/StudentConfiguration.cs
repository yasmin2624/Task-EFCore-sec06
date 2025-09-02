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
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.StudentId);


            builder.Property(s => s.FullName).IsRequired().HasMaxLength(200);

            builder.Property(s => s.Email).IsRequired().HasMaxLength(150);
            builder.HasIndex(s => s.Email).IsUnique();

            builder.Property(s => s.Phone).HasMaxLength(20);

            builder.Property(s => s.Address).HasMaxLength(300);

            builder.HasOne(s => s.Department).WithMany(d => d.Students).HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
