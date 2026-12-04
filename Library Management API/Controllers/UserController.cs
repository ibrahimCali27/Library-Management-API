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
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserAppService _userService;

        public UserController(IUserAppService userService)
        {
            _userService = userService;
        }
        [AllowAnonymous]
        [HttpPost("Create")]
        public async Task<IActionResult> CreateUser(UserCreateDto dto)
        {
            var result = await _userService.CreateUserAsync(dto);

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("Login")]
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
        [HttpPut("Update-User")]
        public async Task<IActionResult> UpdateUserAsync(UserUpdateDto dto)
        {
            var result = await _userService.UpdateUserAsync(dto);

            return Ok(result);
        }
        [Authorize]
        [HttpPut("Update-Membership")]
        public async Task<IActionResult> UpdateMembershipAsync(MembershipUpdateDto dto)
        {

            var result = await _userService.UpdateMembershipAsync(dto);

            return Ok(result);
        }
        [Authorize]
        [HttpDelete("Delete-User")]
        public async Task<IActionResult> DeleteUserAsync()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            return Ok(new
            {
                Role = role,
                IsAdmin = User.IsInRole("Admin")
            });
        }
    }
}
