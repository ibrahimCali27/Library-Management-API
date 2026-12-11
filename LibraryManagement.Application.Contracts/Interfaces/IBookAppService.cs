using LibraryManagement.Application.Contracts.ApiResults;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;

namespace LibraryManagement.Application.Contracts.Interfaces
{
    public interface IBookAppService
    {
        Task<ApiResults<BookDto>> GetAsync(Guid id);
        Task<ApiResultList<BookDto>> GetListAsync(BookListSearchDto filter);
        Task<ApiResults<Guid>> CreateAsync(BookCreateDto dto);
        Task<ApiResults<BookDto>> UpdateAsync(Guid id, BookUpdateDto dto);
        Task<ApiResult> DeleteAsync(Guid id);
        Task<ApiResults<BookBorrowDto>> BorrowAsync(Guid bookId);
        Task<ApiResults<BookBorrowDto>> ReturnAsync(Guid borrowId);
        Task<ApiResultList<BookBorrowDto>> GetMyBorrowsAsync();
    }
}
