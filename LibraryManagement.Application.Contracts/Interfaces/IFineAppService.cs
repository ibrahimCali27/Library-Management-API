using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;
using LibraryManagement.Application.Contracts.ApiResults;
namespace LibraryManagement.Application.Contracts.Interfaces
{
    public interface IFineAppService
    {
        Task<ApiResults<List<FineDto>>> CreateAsync();
        Task<ApiResults<bool>> UpdateAsync();
        Task<ApiResults<FineDto>> PayAsync(Guid UserBookId,PayFineDto dto);
        Task<ApiResults<List<FineDto>>> ViewAsync(Guid id);
    }
}
