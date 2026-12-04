using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Domain.DomainService;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;
using LibraryManagement.EntityFrameworkCore.Library_DbContext;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

using System.Text;

namespace LibraryManagement.Application.Repository
{
    public class BookRepository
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
            if (ToBeDeletedBook != null)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookAlreadyExists);
            }
        }
        public async Task<Book> GetBookAsync(int BookId) => await _context.Books.FindAsync(BookId);
        public async Task<Book> AddBookAsync(BookCreateDto dto)
        {
            var Book = new Book
            {
                Name = dto.Name,
                Writer = dto.Writer,
                Genre = dto.Genre,
                Count = dto.Count,
                BookISBN = dto.BookISBN
            };
            _context.Books.Add(Book);
            await _context.SaveChangesAsync();
            return Book;
        }
        //Delete Book Repository
        public async Task CheckExistingBookAsync(string BookISBN)
        {
            {
                var ExistingBook = await _context.Books.FirstOrDefaultAsync(x => x.BookISBN == BookISBN);
                
                if (ExistingBook == null)
                {
                    throw new BusinessException(LibraryDomainErrorCodes.BookNotFound);
                }

            }
        }
        public async Task<int> DeleteBookCountAsync(int id)
        {
            int deletedRows = await _context.Books.Where(x => x.Id == id).ExecuteDeleteAsync();
            await _context.SaveChangesAsync();
            return deletedRows;
        }
        //Update Book Repository
        public async Task<Book> UpdateBookAsync(BookUpdateDto dto)
        {
            Book ExistingBook = await _context.Books.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (ExistingBook == null) { throw new BusinessException(LibraryDomainErrorCodes.BookNotFound); }
            bool noChanges =
            ExistingBook.Name == dto.Name &&
            ExistingBook.Writer == dto.Writer &&
            ExistingBook.Genre == dto.Genre &&
            ExistingBook.Count == dto.Count &&
            ExistingBook.BookISBN == dto.BookISBN;

            if (noChanges)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookNotChanged);
            }
            if (dto.Count < 0) { throw new BusinessException(LibraryDomainErrorCodes.BookCountNegative);}
            ExistingBook.Name = dto.Name;
            ExistingBook.Writer = dto.Writer;
            ExistingBook.Genre = dto.Genre;
            ExistingBook.Count = dto.Count;
            ExistingBook.BookISBN = dto.BookISBN;
            return ExistingBook;
        }
        //Borrow-Return Book Repositories
        /*public async Task<UserBook> BorrowBook()
        {
            var activeBorrowCount = await _context.UserBook
    .CountAsync(x =>
        x.UserId == UserId &&
        !x.IsReturned);

            if (activeBorrowCount >= user.Membership.BorrowLimit)
            {
                _logger.LogWarning("Daha fazla kitap ödünç alamazsın.");
                return false;
            }

            _context.UserBook.Add(userBook);
            return userBook;
        }*/
        public async Task<List<BookListFilterDto>> GetFilteredBooksAsync(
    BookListFilterDto filter)
        {
            var query = _context.Books
                .AsNoTracking()
                .AsQueryable();
            var AllEmpty = string.IsNullOrWhiteSpace(filter.Genre) && string.IsNullOrWhiteSpace(filter.Writer) && string.IsNullOrWhiteSpace(filter.Name);
            if (AllEmpty) { throw new BusinessException(LibraryDomainErrorCodes.BookNotFound); }
            if (!string.IsNullOrWhiteSpace(filter.Genre))
                query = query.Where(b => b.Genre == filter.Genre);

            if (!string.IsNullOrWhiteSpace(filter.Writer))
                query = query.Where(b => b.Writer == filter.Writer);

            if (!string.IsNullOrWhiteSpace(filter.Name))
                query = query.Where(b => b.Name.Contains(filter.Name));

            List<BookListFilterDto> bookListFilterDtos = await query
                .Select(b => new BookListFilterDto
                {
                    Name = b.Name,
                    Genre = b.Genre,
                    Writer = b.Writer
                })
                .ToListAsync();
            return bookListFilterDtos;
        }
    }
}
