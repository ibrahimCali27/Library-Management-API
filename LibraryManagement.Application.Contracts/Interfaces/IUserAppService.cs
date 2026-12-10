using LibraryManagement.Application.Contracts.ApiResults;
using LibraryManagement.Application.Contracts.DTOs.Auth_DTOs;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using System.ComponentModel.DataAnnotations;
namespace LibraryManagement.Application.Contracts.Interfaces
{
    public interface IUserAppService
    {
        Task<ApiResults<AuthResponseDto>> CreateAsync(UserCreateDto dto);
        Task<ApiResults<UserBaseDto>> UpdateAsync(UserUpdateDto dto);
        Task<ApiResults<MembershipUpdateDto>> UpdateMembershipAsync(MembershipUpdateDto dto);
        Task<ApiResults<AuthResponseDto>> LoginAsync(LoginDto dto);
        Task<ApiResult> DeleteUserAsync(int  id);
    }
}
