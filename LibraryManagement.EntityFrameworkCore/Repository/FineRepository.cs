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
    public class FineRepository : IFineRepository
    {
        private readonly LibraryDbContext _context;
        private readonly IHttpContextAccessor httpContextAccessor;

        public FineRepository(LibraryDbContext context, IHttpContextAccessor HttpContextAccessor)
        {
            _context = context;
            httpContextAccessor = HttpContextAccessor;
        }
        public Task<Fine> GetFineToPay(Guid UserId,Guid UserBookId)
        {
            return _context.Fines.Include(x => x.UserBook).FirstOrDefaultAsync(x => x.UserBookId == UserBookId && x.UserBook.UserId == UserId);
        }
        public async Task<List<Fine>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Fines
                .Include(f => f.UserBook)
                .Where(f => f.UserBook != null && f.UserBook.UserId == userId)
                .ToListAsync();
        }

        public async Task<List<Guid>> GetAllUserBookIdsAsync()
        {
            return await _context.Fines
                .Select(f => f.UserBookId)
                .Distinct()
                .ToListAsync();
        }

        public async Task AddAsync(Fine fine)
        {
            await _context.Fines.AddAsync(fine);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Fine>> GetFinesWhereBookIsReturnedAsync()
        {
            return await _context.Fines
                .Include(f => f.UserBook)
                .Where(f => !f.IsReturned && f.UserBook != null && f.UserBook.IsReturned)
                .ToListAsync();
        }

        public async Task<Fine> CreateFine(Guid Id)
        {
            var fine = new Fine
            {
                UserBookId = Id,
                Price = LibraryConsts.FineAmountPerDay,
                FineDate = DateOnly.FromDateTime(DateTime.Now),
                IsReturned = false,
                IsPaid = false
            };

            await AddAsync(fine);
            await _context.SaveChangesAsync();
            return fine;
        }

        public async Task SaveFineDataAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
