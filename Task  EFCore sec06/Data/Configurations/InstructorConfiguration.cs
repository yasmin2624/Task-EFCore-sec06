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
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.InstructorId);
            builder.Property(i => i.FullName).IsRequired().HasMaxLength(200);
            builder.Property(i => i.Email).IsRequired().HasMaxLength(150);
            builder.HasIndex(i => i.Email).IsUnique();
            builder.Property(i => i.Phone).HasMaxLength(20);
            builder.Property(i => i.HireDate).IsRequired();


            builder.HasOne(i => i.Department)
            .WithMany(d => d.Instructors)
            .HasForeignKey(i => i.DepartmentId)
            .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
