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
        public async Task CheckNonExistingBookAsync(Guid id)
        {
            var ToBeDeletedBook = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
            if (ToBeDeletedBook == null)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookNotFound);
            }
        }
        public async Task<Book> GetBookAsync(Guid BookId)
        {
            return await _context.Books.FindAsync(BookId);
        }
        public async Task<Book> GetBookByBorrowAsync(Guid borrowId)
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
        public async Task<Guid> DeleteBookCountAsync(Guid id)
        {
            var deletedRows = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
            deletedRows.IsDeleted = true;
            await _context.SaveChangesAsync();
            return deletedRows.Id;
        }
        //Update Book Repository
        public async Task<Book> UpdateBookAsync(Guid Id,string BookISBN)
        {
            Book ExistingBook = await _context.Books.FirstOrDefaultAsync(x => x.Id == Id);
            if (ExistingBook == null) { throw new BusinessException(LibraryDomainErrorCodes.BookNotFound); }
            Book ExistingISBN = await _context.Books.FirstOrDefaultAsync(x =>x.BookISBN == BookISBN);
            if(ExistingISBN != null && ExistingISBN.Id != ExistingBook.Id) throw new BusinessException(LibraryDomainErrorCodes.ISBNAlreadyExists);
            return ExistingBook;
        }
        public async Task CheckUpdatedBook(string ISBN,Guid ID)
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
            //var AllEmpty = string.IsNullOrWhiteSpace(Genre) && string.IsNullOrWhiteSpace(Writer) && string.IsNullOrWhiteSpace(Name);
            //if (AllEmpty) { throw new BusinessException(LibraryDomainErrorCodes.BookNotFound); }
            if (!string.IsNullOrWhiteSpace(Genre))
                query = query.Where(b => b.Genre == Genre);

            if (!string.IsNullOrWhiteSpace(Writer))
                query = query.Where(b => b.Writer == Writer);

            if (!string.IsNullOrWhiteSpace(Name))
                query = query.Where(b => b.Name.Contains(Name));

            return await query.ToListAsync();
        }
        public async Task SaveBookDataAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<UserBook> GetActiveBorrowAsync(Guid UserBookId)
        {
            var borrowRecord = await _context.UserBook.Include(x => x.Fine)
                .FirstOrDefaultAsync(x =>
                    x.Id == UserBookId &&
                    x.IsReturned == false);

            if (borrowRecord == null)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BorrowRecordNotFound);
            }
            
            return borrowRecord;
        }
        public async Task<int> GetActiveBorrowByUserAsync(Guid UserId)
        {
            var activeBorrowCount = await _context.UserBook
            .CountAsync(ub => ub.UserId == UserId && !ub.IsReturned);
            return activeBorrowCount;
        }
    }
}
