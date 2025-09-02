using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task__EFCore_sec06.Data.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int LibraryId { get; set; }


        // Navigations
        public Library Library { get; set; }
        public ICollection<BookLoan> BookLoans { get; set; }
    }
}
