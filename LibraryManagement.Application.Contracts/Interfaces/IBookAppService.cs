using LibraryManagement.Application.Contracts.ApiResults;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;

namespace LibraryManagement.Application.Contracts.Interfaces
{
    public interface IBookAppService
    {
        Task<ApiResults<BookDto>> GetAsync(int id);
        Task<ApiResultList<BookDto>> GetListAsync(BookListSearchDto filter);
        Task<ApiResults<int>> CreateAsync(BookCreateDto dto);
        Task<ApiResults<BookDto>> UpdateAsync(int id, BookUpdateDto dto);
        Task<ApiResult> DeleteAsync(int id);
        Task<ApiResults<BookBorrowDto>> BorrowAsync(int bookId);
        Task<ApiResults<BookBorrowDto>> ReturnAsync(int borrowId);
        Task<ApiResultList<BookBorrowDto>> GetMyBorrowsAsync();
    }
}
