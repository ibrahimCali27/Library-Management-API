using LibraryManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Domain.IRepositories
{
    public interface IFineRepository
    {
        public Task<Fine> GetFineToPay(int UserId, int UserBookId);
        public  Task<List<Fine>> GetByUserIdAsync(int userId);
        public Task<List<int>> GetAllUserBookIdsAsync();
        public Task AddAsync(Fine fine);
        public Task<List<Fine>> GetFinesWhereBookIsReturnedAsync();
        public Task<Fine> CreateFine(int Id);
    }
}
