using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.IRepositories;
using LibraryManagement.Domain.Shared;
using LibraryManagement.EntityFrameworkCore.Library_DbContext;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.EntityFrameworkCore.Repository
{
    public class UserBookRepository : IUserBookRepository
    {
        private readonly LibraryDbContext _context;
        private readonly IHttpContextAccessor httpContextAccessor;

        public UserBookRepository(LibraryDbContext context, IHttpContextAccessor HttpContextAccessor)
        {
            _context = context;
            httpContextAccessor = HttpContextAccessor;
        }
        public async Task AddBorrowRecord(UserBook userBook)
        {
            _context.UserBook.Add(userBook);
            await _context.SaveChangesAsync();
        }
        public async Task<int> GetBorrowCount(Guid userId)
        {
            return await _context.UserBook
                .CountAsync(x => x.UserId == userId && !x.IsReturned);
        }

        public async Task<List<UserBook>> GetOverdueUnreturnedBooksAsync(DateOnly currentDate)
        {
            return await _context.UserBook
                .Where(ub => !ub.IsReturned && ub.ReturnDate < currentDate)
                .ToListAsync();
        }

        public async Task<List<UserBook>> GetOverdueUnreturnedBooksWithFinesAsync(DateOnly currentDate)
        {
            return await _context.UserBook
                .Include(ub => ub.Fine)
                .Where(ub => !ub.IsReturned && ub.ReturnDate < currentDate)
                .ToListAsync();
        }
        public async Task<List<UserBook>> BorrowBooksRecordAsync(Guid UserId)
        {
            var BorrowedBooks = await _context.UserBook
                .Where(x => !x.IsReturned).Where(x => x.UserId == UserId)
                .ToListAsync();

            if (BorrowedBooks.Count == 0)
            {

                throw new BusinessException(LibraryDomainErrorCodes.BookNotFound);
            }
            return BorrowedBooks;
        }

    }
}
