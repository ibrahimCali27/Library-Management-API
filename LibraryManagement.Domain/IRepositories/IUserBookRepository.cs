using LibraryManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Domain.IRepositories
{
    public interface IUserBookRepository
    {
        public Task AddBorrowRecord(UserBook userBook);
        public Task<int> GetBorrowCount(int userId);
        public Task<List<UserBook>> GetOverdueUnreturnedBooksAsync(DateOnly currentDate);
        public Task<List<UserBook>> GetOverdueUnreturnedBooksWithFinesAsync(DateOnly currentDate);
        public Task<List<UserBook>> BorrowBooksRecordAsync(int UserId);

    }
}
