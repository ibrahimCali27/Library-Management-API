using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.IRepositories;
using LibraryManagement.Domain.Shared;
using LibraryManagement.Domain.Shared.Enums;
using LibraryManagement.EntityFrameworkCore.Library_DbContext;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryManagement.EntityFrameworkCore.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly LibraryDbContext _context;

        public UserRepository(LibraryDbContext context)
        {
            _context = context;
        }
        //CreateUser Repository
        public async Task<User?> GetByIdAsync(Guid userId)
        {
            var User = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == userId) ?? throw new BusinessException(
                    LibraryDomainErrorCodes.UserNotFound);
            return User;
        }
        public async Task<User?> GetByIdWithMembershipAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Membership)
                .FirstOrDefaultAsync(u => u.Id == id) ?? throw new BusinessException(LibraryDomainErrorCodes.UserNotFound); 
        }
        public async Task<User?> CheckUserExists(string Email)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == Email);
            
            return existingUser;
        }

        public async Task CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
        //UpdateUser Repository
        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
        //Login Repository
        public async Task<User?> LoginUserGetAsync(string email)
        {
            return await _context.Users
                .Include(x => x.Membership)
                .FirstOrDefaultAsync(x => x.Email == email);
        }
        //UpdateMembership Repository
        public async Task CheckMembershipApproval(MembershipType membershipType,decimal Price,User User)
        { 
            int borrowedBooksCount = await _context.UserBook
    .CountAsync(x => x.UserId == User.Id && x.IsReturned==false);

            var targetMembership = await _context.Memberships
    .FirstOrDefaultAsync(x => x.Type.Equals(membershipType)) ?? throw new BusinessException(LibraryDomainErrorCodes.MembershipNotFound);
            int NewBorrowLimit = targetMembership.BorrowLimit;

            if (!User.Membership.IsUnlimited && borrowedBooksCount > NewBorrowLimit)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BorrowLimitExceeded);
            }
            if (targetMembership.Price > Price) { throw new BusinessException(LibraryDomainErrorCodes.NotEnoughForMembership); }
            User.MembershipId = targetMembership.Id;
            _context.Users.Update(User);

            await _context.SaveChangesAsync();
        }
        public async Task DeleteByIdAsync(Guid id) 
        {
            await _context.Users.Where(x=>x.Id == id).ExecuteDeleteAsync();
            await _context.SaveChangesAsync();
        }
        public async Task CheckDeleteConditionsAsync(Guid id)
        {
            var UserBooks = await _context.UserBook
                .Include(x=>x.Fine)
                .FirstOrDefaultAsync(x => x.UserId == id);
            if (UserBooks != null) { throw new BusinessException(LibraryDomainErrorCodes.BookNotReturned); }
            else if(UserBooks.Fine != null){
                throw new BusinessException(LibraryDomainErrorCodes.FineMustPaid);
            }
            var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            User.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }
}
