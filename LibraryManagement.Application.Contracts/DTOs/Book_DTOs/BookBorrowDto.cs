using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.DTOs.Book_DTOs
{
    public class BookBorrowDto
    {
        public int Id {  get; set; }
        public int BookId {  get; set; }
        public string BookName {  get; set; }
        public DateOnly BorrowDate {  get; set; }
        public DateOnly ReturnDate {  get; set; }
        public bool IsReturned { get; set; }
    }
}
