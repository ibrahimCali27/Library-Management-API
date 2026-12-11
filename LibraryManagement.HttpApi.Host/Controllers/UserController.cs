using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using LibraryManagement.Application.Contracts.Interfaces;
using LibraryManagement.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibraryManagement.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api")]
    public class UserController : ControllerBase
    {
        private readonly IUserAppService _userService;

        public UserController(IUserAppService userService)
        {
            _userService = userService;
        }
        [AllowAnonymous]
        [HttpPost("auth/register")]
        public async Task<IActionResult> CreateUser(UserCreateDto dto)
        {
            var result = await _userService.CreateAsync(dto);

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("auth/login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _userService.LoginAsync(dto);
            if (result == null)
            {
                return Unauthorized(new
                {
                    Message = "Geçersiz e-posta veya şifre."
                });
            }
            return Ok(result);
        }
        [Authorize]
        [HttpPut("users/me")]
        public async Task<IActionResult> UpdateUserAsync(UserUpdateDto dto)
        {
            var result = await _userService.UpdateAsync(dto);

            return Ok(result);
        }
        [Authorize]
        [HttpPut("users/me/membership")]
        public async Task<IActionResult> UpdateMembershipAsync(MembershipUpdateDto dto)
        {

            var result = await _userService.UpdateMembershipAsync(dto);

            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("DELETE api/users/{id}")]
        public async Task<IActionResult>DeleteUserAsync(Guid id)
        {
            var result = await _userService.DeleteUserAsync(id);
            return Ok(result);
        }
    }
}
