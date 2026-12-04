using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;
using LibraryManagement.EntityFrameworkCore.Library_DbContext;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace LibraryManagement.Application.Repository
{
    public class UserRepository 
    {
        private readonly LibraryDbContext _context;
        private readonly IHttpContextAccessor httpContextAccessor;

        public UserRepository(LibraryDbContext context,IHttpContextAccessor HttpContextAccessor)
        {
            _context = context;
            httpContextAccessor = HttpContextAccessor;
        }
        //CreateUser Repository
        public async Task<User?> GetByIdAsync()
        {
            var userId = int.Parse(
    httpContextAccessor.HttpContext.User
        .FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var User = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == userId) ?? throw new BusinessException(
                    LibraryDomainErrorCodes.UserNotFound);
            return User;
        }
        public async Task<User?> CheckUserExists(UserCreateDto dto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (existingUser != null)
            {
                throw new BusinessException(
                    LibraryDomainErrorCodes.UserAlreadyExists);
            }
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
        public async Task<User?> LoginUserGetAsync(LoginDto dto)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
        }
        //UpdateMembership Repository
        public async Task CheckMembershipApproval(MembershipUpdateDto dto,User User)
        {
            var httpUser = httpContextAccessor.HttpContext?.User;

            var userIdClaim = httpUser?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? httpUser?.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                throw new UnauthorizedAccessException("Geçersiz veya eksik kullanıcı token'ı.");
            }
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId) ?? throw new BusinessException(LibraryDomainErrorCodes.UserNotFound);
            int borrowedBooksCount = await _context.UserBook
    .CountAsync(x => x.UserId == User.Id && x.IsReturned==false);

            var targetMembership = await _context.Memberships
    .FirstOrDefaultAsync(x => x.Type.Equals(dto.MembershipType)) ?? throw new BusinessException(LibraryDomainErrorCodes.MembershipNotFound);
            int NewBorrowLimit = targetMembership.BorrowLimit;

            if (!User.Membership.IsUnlimited && borrowedBooksCount > NewBorrowLimit)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BorrowLimitExceeded);
            }
            if (targetMembership.Price > dto.Price) { throw new BusinessException(LibraryDomainErrorCodes.NotEnoughMoney); }
            User.MembershipId = targetMembership.Id;
            _context.Users.Update(User);

            await _context.SaveChangesAsync();
        }
    }
}
