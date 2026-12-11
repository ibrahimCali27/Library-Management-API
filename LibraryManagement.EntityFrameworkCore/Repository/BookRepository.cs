using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.IRepositories;
using LibraryManagement.Domain.Shared;
using LibraryManagement.EntityFrameworkCore.Library_DbContext;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace LibraryManagement.EntityFrameworkCore.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        private readonly IHttpContextAccessor httpContextAccessor;

        public BookRepository(LibraryDbContext context, IHttpContextAccessor HttpContextAccessor)
        {
            _context = context;
            httpContextAccessor = HttpContextAccessor;
        }
        //Add Book Repository
        public async Task CheckNonExistingBookAsync(int id)
        {
            var ToBeDeletedBook = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
            if (ToBeDeletedBook == null)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookNotFound);
            }
        }
        public async Task<Book> GetBookAsync(int BookId)
        {
            return await _context.Books.FindAsync(BookId);
        }
        public async Task<Book> GetBookByBorrowAsync(int borrowId)
        {
            return await _context.Books
                .Include(b => b.UserBooks)
                .FirstOrDefaultAsync(b => b.UserBooks.Any(br => br.Id == borrowId));
        }
        public async Task<Book> AddBookAsync(Book Book)
        {
            _context.Books.Add(Book);
            await _context.SaveChangesAsync();
            return Book;
        }
        //Delete Book Repository
        public async Task CheckExistingBookAsync(string BookISBN)
        {
            
                var ExistingBook = await _context.Books.FirstOrDefaultAsync(x => x.BookISBN == BookISBN);

                if (ExistingBook != null)
                {
                    throw new BusinessException(LibraryDomainErrorCodes.BookAlreadyExists);
                }

            
        }
        public async Task<int> DeleteBookCountAsync(int id)
        {
            int deletedRows = await _context.Books.Where(x => x.Id == id).ExecuteDeleteAsync();
            await _context.SaveChangesAsync();
            return deletedRows;
        }
        //Update Book Repository
        public async Task<Book> UpdateBookAsync(int Id,string BookISBN)
        {
            Book ExistingBook = await _context.Books.FirstOrDefaultAsync(x => x.Id == Id);
            if (ExistingBook == null) { throw new BusinessException(LibraryDomainErrorCodes.BookNotFound); }
            Book ExistingISBN = await _context.Books.FirstOrDefaultAsync(x =>x.BookISBN == BookISBN);
            if(ExistingISBN != null && ExistingISBN.Id != ExistingBook.Id) throw new BusinessException(LibraryDomainErrorCodes.ISBNAlreadyExists);
            return ExistingBook;
        }
        public async Task CheckUpdatedBook(string ISBN,int ID)
        {
            var ExistingBook = await _context.Books.FirstOrDefaultAsync(x => x.BookISBN == ISBN);

            if (ExistingBook != null && ExistingBook.Id != ID)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookAlreadyExists);
            }
        }
        public async Task<List<Book>> GetFilteredBooksAsync(string Genre, string Writer, string Name)
        {
            var query = _context.Books
                .AsNoTracking()
                .AsQueryable();
            var AllEmpty = string.IsNullOrWhiteSpace(Genre) && string.IsNullOrWhiteSpace(Writer) && string.IsNullOrWhiteSpace(Name);
            if (AllEmpty) { throw new BusinessException(LibraryDomainErrorCodes.BookNotFound); }
            if (!string.IsNullOrWhiteSpace(Genre))
                query = query.Where(b => b.Genre == Genre);

            if (!string.IsNullOrWhiteSpace(Writer))
                query = query.Where(b => b.Writer == Writer);

            if (!string.IsNullOrWhiteSpace(Name))
                query = query.Where(b => b.Name.Contains(Name));

            List<Book> bookListFilterDtos = await query
            .Select(b => new Book
                {
                    Name = b.Name,
                    Genre = b.Genre,
                    Writer = b.Writer
                })
                .ToListAsync();

            return bookListFilterDtos;
        }
        public async Task SaveBookDataAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<UserBook> GetActiveBorrowAsync(int UserBookId)
        {
            var borrowRecord = await _context.UserBook
                .FirstOrDefaultAsync(x =>
                    x.Id == UserBookId &&
                    !x.IsReturned);

            if (borrowRecord == null)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BorrowRecordNotFound);
            }
            
            return borrowRecord;
        }
    }
}
