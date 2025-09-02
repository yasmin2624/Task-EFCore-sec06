using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task__EFCore_sec06.Data.Models
{
    public class BookLoan
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public int StudentId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }


        // Navigations
        public Book Book { get; set; }
        public Student Student { get; set; }
    }
}
