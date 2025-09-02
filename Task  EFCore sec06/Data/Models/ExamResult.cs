using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task__EFCore_sec06.Data.Models
{
    public class ExamResult
    {
        public int ExamResultId { get; set; }
        public int ExamId { get; set; }
        public int StudentId { get; set; }
        public decimal Score { get; set; } 


        // Navigations
        public Exam Exam { get; set; }
        public Student Student { get; set; }
    }
}
