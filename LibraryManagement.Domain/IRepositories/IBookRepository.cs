using LibraryManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Domain.IRepositories
{
    public interface IBookRepository 
    {
        public Task CheckNonExistingBookAsync(Guid id);
        public  Task<Book> GetBookAsync(Guid id);
        public  Task<Book> AddBookAsync(Book Book);
        public  Task CheckExistingBookAsync(string String);
        public  Task<Book> UpdateBookAsync(Guid Id, string BookISBN);
        public  Task<Guid> DeleteBookCountAsync(Guid id);
        public  Task<List<Book>> GetFilteredBooksAsync(string Genre,string Writer,string Name);
    }
}
