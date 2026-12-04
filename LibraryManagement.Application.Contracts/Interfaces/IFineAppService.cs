using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Application.Contracts;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;
namespace LibraryManagement.Application.Contracts.Interfaces
{
    public interface IFineAppService
    {
        Task<ApiResult<List<FineDto>>> CreateFineAsync();
        Task<ApiResult<bool>> UpdateFineAsync();
        Task<ApiResult<Fine>> PayFineAsync(int UserBookId,PayFineDto dto);
        Task<ApiResult<List<FineDto>>> ViewFineAsync(ViewFineDto dto);
    }
}
