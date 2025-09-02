using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task__EFCore_sec06.Data.Models
{
    public class Library
    {
        public int LibraryId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }


        // Navigations
        public ICollection<Book> Books { get; set; }
    }
}
