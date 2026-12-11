using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Domain.IRepositories
{
    public interface IUserRepository
    {
        public Task<User?> GetByIdAsync(Guid UserId);
        public Task<User?> CheckUserExists(string Email);
        public Task CreateUserAsync(User user);
        public Task UpdateAsync(User user);
        public Task<User?> LoginUserGetAsync(string Email);
        public Task CheckMembershipApproval(MembershipType membershipType, decimal Price, User User);

    }
}
