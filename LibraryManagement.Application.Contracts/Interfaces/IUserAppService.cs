using LibraryManagement.Application.Contracts.DTOs.Auth_DTOs;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using System.ComponentModel.DataAnnotations;
namespace LibraryManagement.Application.Contracts.Interfaces
{
    public interface IUserAppService
    {
        Task<ApiResult<AuthResponseDto>> CreateUserAsync(UserCreateDto dto);
        Task<ApiResult<UserBaseDto>> UpdateUserAsync(UserUpdateDto dto);
        Task<ApiResult<MembershipUpdateDto>> UpdateMembershipAsync(MembershipUpdateDto dto);
        Task<ApiResult<AuthResponseDto>> LoginAsync(LoginDto dto);
    }
}
