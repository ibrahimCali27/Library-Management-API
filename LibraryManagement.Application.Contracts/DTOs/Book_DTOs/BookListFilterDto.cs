using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.DTOs.Book_DTOs
{
    public class BookListSearchDto
    {       
            
            public string Writer { get; set; }
            public string Genre { get; set; }
            public string Name { get; set; }
    }
    public class BookDto
    {
        public int BookId { get; set; }
        public string Writer { get; set; }
        public string Genre { get; set; }
        public string Name { get; set; }
        public string BookISBN { get; set; }
        public int Count { get; set; }
    }
}
