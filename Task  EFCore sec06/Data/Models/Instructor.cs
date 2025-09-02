using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task__EFCore_sec06.Data.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public DateTime HireDate { get; set; }
        public int DepartmentId { get; set; }


        // Navigations
        public Department Department { get; set; } // many to 1
        public Department? HeadedDepartment { get; set; } // 1–1 
        public ICollection<CourseSchedule> CourseSchedules { get; set; }
    }
}
