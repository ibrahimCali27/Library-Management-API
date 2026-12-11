using LibraryManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Domain.IRepositories
{
    public interface IFineRepository
    {
        public Task<Fine> GetFineToPay(Guid UserId, Guid UserBookId);
        public  Task<List<Fine>> GetByUserIdAsync(Guid userId);
        public Task<List<Guid>> GetAllUserBookIdsAsync();
        public Task AddAsync(Fine fine);
        public Task<List<Fine>> GetFinesWhereBookIsReturnedAsync();
        public Task<Fine> CreateFine(Guid Id);
    }
}
