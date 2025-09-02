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
    public class CourseScheduleConfiguration : IEntityTypeConfiguration<CourseSchedule>
    {
        public void Configure(EntityTypeBuilder<CourseSchedule> builder)
        {
            builder.HasKey(s => s.ScheduleId);
            builder.Property(s => s.DayOfWeek).IsRequired().HasMaxLength(20);
            builder.Property(s => s.StartTime).IsRequired();
            builder.Property(s => s.EndTime).IsRequired();
            builder.HasCheckConstraint("CK_Schedule_Time_Order", "StartTime < EndTime");


            builder.HasOne(s => s.Course)
            .WithMany(c => c.CourseSchedules)
            .HasForeignKey(s => s.CourseId)
            .OnDelete(DeleteBehavior.Cascade);


            builder.HasOne(s => s.Instructor)
            .WithMany(i => i.CourseSchedules)
            .HasForeignKey(s => s.InstructorId)
            .OnDelete(DeleteBehavior.Cascade);


            builder.HasOne(s => s.Classroom)
            .WithMany(r => r.CourseSchedules)
            .HasForeignKey(s => s.ClassroomId)
            .OnDelete(DeleteBehavior.Cascade);
        }

    
    }
}
