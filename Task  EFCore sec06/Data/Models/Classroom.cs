using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task__EFCore_sec06.Data.Models
{
    public class Classroom
    {
        public int ClassroomId { get; set; }
        public string Building { get; set; }
        public string RoomNumber { get; set; }
        public int Capacity { get; set; }


        // Navigations
        public ICollection<CourseSchedule> CourseSchedules { get; set; }
    }
}
