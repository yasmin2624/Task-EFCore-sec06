using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task__EFCore_sec06.Data.Models
{
    public class CourseSchedule
    {
        public int ScheduleId { get; set; }
        public int CourseId { get; set; }
        public int InstructorId { get; set; }
        public int ClassroomId { get; set; }
        public string DayOfWeek { get; set; } 
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }


        // Navigations
        public Course Course { get; set; }
        public Instructor Instructor { get; set; }
        public Classroom Classroom { get; set; }
    }
}
