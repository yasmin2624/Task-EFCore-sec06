using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task__EFCore_sec06.Data.Models;

namespace Task__EFCore_sec06.Data.Configurations
{
    public class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Classroom> builder)
        {
            builder.HasKey(c => c.ClassroomId);
            builder.Property(c => c.Building).IsRequired().HasMaxLength(100);
            builder.Property(c => c.RoomNumber).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Capacity).IsRequired();
            builder.HasCheckConstraint("CK_Classroom_Capacity_Positive", "Capacity > 0");
        }
    }
}
