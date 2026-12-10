using LibraryManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Domain.IRepositories
{
    public interface IBookRepository 
    {
        public Task CheckNonExistingBookAsync(int id);
        public  Task<Book> GetBookAsync(int id);
        public  Task<Book> AddBookAsync(Book Book);
        public  Task CheckExistingBookAsync(string String);
        public  Task<Book> UpdateBookAsync(int Id, string BookISBN);
        public  Task<int> DeleteBookCountAsync(int id);
        public  Task<List<Book>> GetFilteredBooksAsync(string Genre,string Writer,string Name);
    }
}
