using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Application.Contracts;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Contracts.Interfaces
{
    public interface IBookAppService
    {
        Task<ApiResult<UserBook>> BorrowBookAsync(int BookId);
        Task<ApiResult<UserBook>> ReturnBookAsync(BookReturnDto dto);
        Task<ApiResult<int>> BookCreateAsync(BookCreateDto dto);
        Task<ApiResult<int>> DeleteBookAsync(int id);
        Task<ApiResult<Book>> UpdateBookAsync(BookUpdateDto dto);
        Task<ApiResult<List<BookListFilterDto>>> ViewBookAsync(BookListFilterDto dto);
        Task<ApiResult<List<UserBook>>> ViewBorrowedBookAsync();
    }
}
